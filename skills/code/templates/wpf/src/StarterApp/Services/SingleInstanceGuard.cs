using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace StarterApp.Services;

/// <summary>
/// Enforces ONE running instance per database (owner requirement). A second copy on the same
/// database is never "a second employee" — it is the same person, same screen, same SQLite file,
/// and it actively corrupts data: SettingsService caches settings per process (so the last saver
/// silently overwrites the other's changes), Product.CurrentQty has no concurrency token (two
/// simultaneous issues lose an update), and an on-exit backup taken while the other instance is
/// still writing produces an inconsistent copy.
///
/// Scoped to the resolved data directory, so genuinely independent setups are still allowed:
/// a different Windows user (own %LOCALAPPDATA% database) or an RDP session can each run their
/// own instance. The name is hashed because mutex names cannot contain path separators.
/// </summary>
public sealed class SingleInstanceGuard : IDisposable
{
    /// <summary>Lets ANY process take the foreground — the running instance is about to be told
    /// to show itself, and only the current foreground process (this one) may grant that right.</summary>
    private const int AsfwAny = -1;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AllowSetForegroundWindow(int dwProcessId);

    private readonly Mutex _mutex;
    private readonly EventWaitHandle _activateSignal;
    private readonly ManualResetEvent _stopListening = new(false);
    private Thread? _listener;

    private SingleInstanceGuard(Mutex mutex, EventWaitHandle activateSignal)
    {
        _mutex = mutex;
        _activateSignal = activateSignal;
    }

    /// <summary>
    /// Claims the single-instance slot for <paramref name="dataDirectory"/>. Returns null when
    /// another instance already owns it — in that case the running instance has been signalled to
    /// bring its window to the front, and this copy should shut down immediately.
    /// </summary>
    public static SingleInstanceGuard? TryAcquire(string dataDirectory)
    {
        var key = Key(dataDirectory);
        var mutex = new Mutex(initiallyOwned: true, $"Local\\{AppInfo.FileName}.Instance.{key}", out var isFirst);
        var signal = new EventWaitHandle(false, EventResetMode.AutoReset, $"Local\\{AppInfo.FileName}.Activate.{key}");

        if (isFirst) return new SingleInstanceGuard(mutex, signal);

        // Someone else owns the database: hand the foreground right over, wake them, and leave.
        mutex.Dispose();
        AllowSetForegroundWindow(AsfwAny);
        signal.Set();
        signal.Dispose();
        return null;
    }

    /// <summary>
    /// Starts listening for a later copy being launched; <paramref name="onActivateRequested"/>
    /// runs on a background thread and must marshal to the UI thread itself.
    /// </summary>
    public void ListenForActivation(Action onActivateRequested)
    {
        ArgumentNullException.ThrowIfNull(onActivateRequested);
        _listener = new Thread(() =>
        {
            WaitHandle[] handles = [_activateSignal, _stopListening];
            while (WaitHandle.WaitAny(handles) == 0)
            {
                try
                {
                    onActivateRequested();
                }
                catch (Exception ex)
                {
                    // A failed activation must never take the running instance down with it.
                    AppLog.Error("SingleInstance.Activate", ex);
                }
            }
        })
        {
            IsBackground = true,
            Name = "single-instance listener"
        };
        _listener.Start();
    }

    /// <summary>Stable, path-separator-free name derived from the database location.</summary>
    private static string Key(string dataDirectory)
    {
        var normalized = dataDirectory.TrimEnd('\\', '/').ToUpperInvariant();
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(hash)[..16];
    }

    public void Dispose()
    {
        _stopListening.Set();
        _listener?.Join(TimeSpan.FromSeconds(1));
        _stopListening.Dispose();
        _activateSignal.Dispose();
        try
        {
            _mutex.ReleaseMutex();
        }
        catch (ApplicationException)
        {
            // Not the owning thread (shutdown raced) — disposing still frees the handle.
        }
        _mutex.Dispose();
    }
}
