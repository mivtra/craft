using System;
using System.IO;
using System.Reflection;

namespace StarterApp;

/// <summary>
/// Product identity — the one source for About, the status bar, window titles, the log
/// file and the data folder [PKG-19]. Rename the product here, in the csproj and in Lang.
/// </summary>
public static class AppInfo
{
    /// <summary>File-system name: data folder, log files, single-instance mutex.</summary>
    public const string FileName = "StarterApp";

    /// <summary>Support e-mail shown in About.</summary>
    public const string SupportEmail = "support@example.com";

    /// <summary>
    /// Data folder: <c>%AppData%\StarterApp</c>, or <c>STARTERAPP_DATA_DIR</c> when set —
    /// tests and screenshots run on a copy and never touch the real data.
    /// </summary>
    public static string DataFolder { get; } =
        Environment.GetEnvironmentVariable(FileName.ToUpperInvariant() + "_DATA_DIR") is { Length: > 0 } dir
            ? dir
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), FileName);

    /// <summary>The version comes from the assembly, never from typed text.</summary>
    public static Version Version =>
        Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion is { } info
        && Version.TryParse(info.Split('+')[0], out var v)
            ? v
            : Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);

    public static string VersionText => Version.ToString(3);
}
