using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Spectrum.Ui.Theming;
using StarterApp.Helpers;
using StarterApp.Services;
using StarterApp.Views;
using StarterApp.Views.Dialogs;

namespace StarterApp;

/// <summary>
/// Startup order [DS-7]: theme before the first window → settings and language → single
/// instance → (product: licence gate, database, login) → main window → automatic backup.
/// </summary>
public partial class App : Application
{
    private SingleInstanceGuard? _instance;
    private DispatcherTimer? _backupTimer;
    private bool _backupRunning;

    public App()
    {
        TableStyles.Register();
        AppDomain.CurrentDomain.UnhandledException += (_, e) => AppLog.Error("Unhandled", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => { AppLog.Error("Task", e.Exception); e.SetObserved(); };
        DispatcherUnhandledException += (_, e) =>
        {
            AppLog.Error("Dispatcher", e.Exception);
            ToastHost.Show(Loc.T("L_UnexpectedError"), ToastKind.Danger);
            e.Handled = true;
        };
    }

    private void App_OnStartup(object sender, StartupEventArgs e)
    {
        // ① Theme before the first window: high contrast wins over both themes.
        ThemePreference.Initialize(AppInfo.DataFolder);
        HighContrast.ApplyIfActive(this);
        ThemeSwitcher.Initialize(this, ThemePreference.Pending == AppTheme.Light);

        // ② Settings and language before any message, so messages come out translated.
        var settings = SettingsService.Instance;
        LocalizationHelper.ApplyLanguage(settings.Current.Language);

        // ③ One instance per data folder: a second launch brings the first one forward.
        _instance = SingleInstanceGuard.TryAcquire(AppInfo.DataFolder);
        if (_instance is null)
        {
            Shutdown();
            return;
        }

        // ④ Product steps go here, in this order: licence gate → database setup → login.

        var main = new MainWindow();
        MainWindow = main;
        _instance.ListenForActivation(() => Dispatcher.Invoke(() =>
        {
            if (MainWindow is not { } current) return;
            if (current.WindowState == WindowState.Minimized) current.WindowState = WindowState.Normal;
            current.Activate();
        }));
        main.Show();
        StartAutoBackup();
    }

    /// <summary>Checked one minute after start, then every 30 minutes, in the background.</summary>
    private void StartAutoBackup()
    {
        _backupTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
        _backupTimer.Tick += async (_, _) =>
        {
            _backupTimer.Interval = TimeSpan.FromMinutes(30);
            if (_backupRunning || !BackupService.IsDue(DateTime.Now)) return;
            _backupRunning = true;
            try { await Task.Run(() => BackupService.CreateBackup("Auto")); }
            catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException) { AppLog.Error("Backup.Auto", ex); }
            finally { _backupRunning = false; }
        };
        _backupTimer.Start();
    }

    /// <summary>
    /// Instant theme switch, no restart: dictionaries are rebuilt with the new palette and the
    /// main window is rebuilt in place at the same size and section, so it looks recolored.
    /// </summary>
    public static void SwitchTheme(bool light)
    {
        if (!ThemeSwitcher.CanSwitch || Current.MainWindow is not MainWindow old || SheetHost.IsOpen) return;
        ThemeSwitcher.Switch(Current, light);
        var fresh = new MainWindow { StartSection = old.CurrentSection, WindowStartupLocation = WindowStartupLocation.Manual };
        var bounds = old.RestoreBounds;
        if (!bounds.IsEmpty)
        {
            fresh.Left = bounds.Left; fresh.Top = bounds.Top; fresh.Width = bounds.Width; fresh.Height = bounds.Height;
        }
        fresh.WindowState = old.WindowState;
        fresh.Opacity = 0;
        Current.MainWindow = fresh;
        fresh.Show();
        fresh.BeginAnimation(UIElement.OpacityProperty, new System.Windows.Media.Animation.DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
        old.Close();
    }
}
