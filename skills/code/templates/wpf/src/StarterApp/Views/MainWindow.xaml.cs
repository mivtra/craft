using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using StarterApp.Helpers;
using StarterApp.Services;
using StarterApp.Views.Dialogs;
using StarterApp.Views.Pages;

namespace StarterApp.Views;

public partial class MainWindow : Window
{
    private const double AutoCollapseWidth = 1100;
    private readonly DispatcherTimer _clock;
    private static AppSettings S => SettingsService.Instance.Current;

    /// <summary>The pages. Add a section here and a nav item in the XAML — nothing else.</summary>
    private static readonly Dictionary<string, Func<FrameworkElement>> Pages = new()
    {
        ["Dashboard"] = () => new DashboardPage(),
        ["Items"] = () => new ItemsPage(),
        ["Settings"] = () => new SettingsPage(),
    };

    public MainWindow()
    {
        InitializeComponent();
        Helpers.ToastHost.Initialize(ToastHost);
        SheetHost.Attach(SheetLayer, SidebarHost, MainColumn);

        _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clock.Tick += (_, _) => DateTimeText.Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        _clock.Start();
        DateTimeText.Text = DateTime.Now.ToString("yyyy-MM-dd  HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        VersionText.Text = "v" + AppInfo.VersionText;
        CompanyText.Text = S.CompanyName;

        InputBindings.Add(new KeyBinding(new RelayAction(() => OnBackupNow(this, new RoutedEventArgs())), Key.B, ModifierKeys.Control));
        InputBindings.Add(new KeyBinding(new RelayAction(() => NavigateToSection("Settings")), Key.OemComma, ModifierKeys.Control));

        Loaded += (_, _) =>
        {
            ApplySidebar();
            RefreshTopbar();
            NavigateToSection(StartSection);
            if (Snapshot.Folder is not null) _ = Snapshot.RunAsync(this, Pages.Keys.ToArray());
        };
        SizeChanged += (_, _) => ApplySidebar();
        Closed += (_, _) => _clock.Stop();

        if (SystemParameters.WorkArea.Width < Width || SystemParameters.WorkArea.Height < Height)
            WindowState = WindowState.Maximized;
    }

    public string StartSection { get; set; } = "Dashboard";
    public string CurrentSection { get; private set; } = "Dashboard";
    public Brush? CurrentHue { get; private set; }
    public string? CurrentIcon { get; private set; }

    // ── Sidebar ──

    private bool Collapsed => S.SidebarCollapsed || ActualWidth is > 0 and < AutoCollapseWidth;

    private void ApplySidebar()
    {
        var collapsed = Collapsed;
        SidebarColumn.Width = new GridLength(collapsed ? (double)FindResource("ToolRailWidth") + 12 : (double)FindResource("SidebarWidth"));
        NavProps.SetCollapsed(SidebarHost, collapsed);
        BrandText.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        BrandImage.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        VersionText.Visibility = collapsed ? Visibility.Collapsed : Visibility.Visible;
        foreach (var rb in NavItems()) rb.ToolTip = collapsed ? rb.Content : null;
    }

    private void OnToggleSidebar(object sender, RoutedEventArgs e)
    {
        if (ActualWidth < AutoCollapseWidth && !S.SidebarCollapsed) return;
        S.SidebarCollapsed = !S.SidebarCollapsed;
        SettingsService.Instance.Save();
        ApplySidebar();
    }

    private void OnBrandClick(object sender, MouseButtonEventArgs e) => NavigateToSection("Dashboard");

    private IEnumerable<Expander> NavGroups() => NavPanel.Children.OfType<Expander>();

    private IEnumerable<RadioButton> NavItems() =>
        NavPanel.Children.OfType<RadioButton>()
            .Concat(NavGroups().SelectMany(g => (g.Content as Panel)?.Children.OfType<RadioButton>() ?? Enumerable.Empty<RadioButton>()));

    private Expander? GroupOf(RadioButton rb) => NavGroups().FirstOrDefault(g => (g.Content as Panel)?.Children.Contains(rb) == true);

    /// <summary>One group open at a time.</summary>
    private void OnGroupExpanded(object sender, RoutedEventArgs e)
    {
        if (e.OriginalSource is not Expander opened) return;
        foreach (var g in NavGroups())
            if (!ReferenceEquals(g, opened)) g.IsExpanded = false;
        MarkActiveGroup();
    }

    private void MarkActiveGroup()
    {
        var active = NavItems().FirstOrDefault(r => r.IsChecked == true);
        var owner = active is null ? null : GroupOf(active);
        foreach (var g in NavGroups()) NavProps.SetHasActive(g, ReferenceEquals(g, owner));
    }

    private bool _syncingNav;

    private void OnNavChecked(object sender, RoutedEventArgs e)
    {
        if (_syncingNav || sender is not RadioButton rb) return;
        if (NavProps.GetSection(rb) is { Length: > 0 } section) NavigateToSection(section);
    }

    /// <summary>
    /// Every route goes through here — menu, keyboard, links inside pages — so the sidebar always
    /// shows where the user is (a menu shortcut that leaves the old item lit is a defect).
    /// </summary>
    public void NavigateToSection(string section)
    {
        if (!Pages.ContainsKey(section)) section = "Dashboard";
        CurrentSection = section;
        var nav = NavItems().FirstOrDefault(rb => NavProps.GetSection(rb) == section);
        CurrentIcon = nav?.Tag as string;
        CurrentHue = nav is null ? null : NavProps.GetHue(nav) ?? (GroupOf(nav) is { } g ? NavProps.GetHue(g) : null);
        SheetHost.ActiveHue = CurrentHue;
        SheetHost.ActiveIcon = CurrentIcon;
        if (nav is not null)
        {
            _syncingNav = true;
            foreach (var other in NavItems())
                if (!ReferenceEquals(other, nav)) other.IsChecked = false;
            nav.IsChecked = true;
            _syncingNav = false;
            if (GroupOf(nav) is { } group) group.IsExpanded = true;
            MarkActiveGroup();
        }
        ShowPage(Pages[section]());
    }

    /// <summary>Soft page entrance [DS-6]: fade + 12 px rise.</summary>
    private void ShowPage(FrameworkElement page)
    {
        ContentHost.Content = page;
        var rise = new TranslateTransform(0, 12);
        page.RenderTransform = rise;
        page.Opacity = 0;
        var ease = new CubicEase { EasingMode = EasingMode.EaseOut };
        page.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220)) { EasingFunction = ease });
        rise.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(12, 0, TimeSpan.FromMilliseconds(260)) { EasingFunction = ease });
    }

    // ── Top bar ──

    private void RefreshTopbar()
    {
        LangButton.Content = Loc.IsArabic ? "English" : "العربية";
        var light = ThemeSwitcher.IsLight;
        ThemeButton.IsEnabled = ThemeSwitcher.CanSwitch;
        ThemeGlyph.Text = light ? "" : "";
        ThemeButton.ToolTip = Loc.T(light ? "L_Theme_Dark" : "L_Theme_Light");
    }

    private void OnToggleLanguage(object sender, RoutedEventArgs e)
    {
        S.Language = Loc.IsArabic ? AppLanguage.English : AppLanguage.Arabic;
        SettingsService.Instance.Save();
        LocalizationHelper.ApplyLanguage(S.Language);
        RefreshTopbar();
        NavigateToSection(CurrentSection);
        ApplySidebar();
    }

    private void OnToggleTheme(object sender, RoutedEventArgs e) => App.SwitchTheme(!ThemeSwitcher.IsLight);

    private void OnBackupNow(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = BackupService.CreateBackup("Manual");
            Helpers.ToastHost.Show(Loc.T("L_BackupDone", System.IO.Path.GetFileName(path)), ToastKind.Success);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            AppLog.Error("Backup.Manual", ex);
            Helpers.ToastHost.Show(Loc.T("L_BackupFailed") + ex.Message, ToastKind.Danger);
        }
    }

    private void OnOpenSettings(object sender, RoutedEventArgs e) => NavigateToSection("Settings");

    private void OnAbout(object sender, RoutedEventArgs e) => new AboutWindow().ShowDialog();

    private void OnExit(object sender, RoutedEventArgs e) => Close();

    /// <summary>Minimal ICommand for key bindings.</summary>
    private sealed class RelayAction(Action run) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => run();
    }
}
