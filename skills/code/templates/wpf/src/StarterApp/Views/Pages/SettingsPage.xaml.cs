using System;
using System.Windows;
using System.Windows.Controls;
using StarterApp.Helpers;
using StarterApp.Services;
using StarterApp.Services.Printing;

namespace StarterApp.Views.Pages;

public partial class SettingsPage : UserControl
{
    private static AppSettings S => SettingsService.Instance.Current;

    public SettingsPage()
    {
        InitializeComponent();
        CompanyBox.Text = S.CompanyName;
        CurrencyBox.Text = S.CurrencySymbol;
        BackupFolderBox.Text = S.BackupFolder;
        ScheduleBox.ItemsSource = new[]
        {
            new { Days = 0, Text = Loc.T("L_Backup_Off") },
            new { Days = 1, Text = Loc.T("L_Backup_Daily") },
            new { Days = 7, Text = Loc.T("L_Backup_Weekly") },
        };
        ScheduleBox.SelectedValue = S.AutoBackupDays;
        KeepBox.Text = S.KeepBackups.ToString();
        ShowLastBackup();
        LoadPrinting();
    }

    private static PrintSettings P => PrintSettings.Current;

    private void LoadPrinting()
    {
        PaperBox.ItemsSource = Enum.GetValues<PaperKind>();
        PaperBox.SelectedItem = P.Paper;
        LandscapeBox.IsChecked = P.Landscape;
        MarginBox.Text = P.MarginMm.ToString();
        LogoHeightBox.Text = P.LogoHeightMm.ToString();
        TopBox.Text = P.ContentTopMm.ToString();
        BottomBox.Text = P.ContentBottomMm.ToString();
        LogoOverBox.IsChecked = P.LogoOverLetterhead;
        FooterBox.Text = P.FooterText;
        ShowImages();
    }

    private void ShowImages()
    {
        LogoState.Text = System.IO.File.Exists(PrintSettings.LogoFile) ? "✓" : "—";
        LetterheadState.Text = System.IO.File.Exists(PrintSettings.LetterheadFile) ? "✓" : "—";
    }

    private static double Mm(string text, double fallback, double min, double max) =>
        double.TryParse(text, out var v) ? Math.Clamp(v, min, max) : fallback;

    private void SavePrinting()
    {
        P.Paper = PaperBox.SelectedItem is PaperKind k ? k : P.Paper;
        P.Landscape = LandscapeBox.IsChecked == true;
        P.MarginMm = Mm(MarginBox.Text, P.MarginMm, 0, 40);
        P.LogoHeightMm = Mm(LogoHeightBox.Text, P.LogoHeightMm, 10, 60);
        P.ContentTopMm = Mm(TopBox.Text, P.ContentTopMm, 0, 120);
        P.ContentBottomMm = Mm(BottomBox.Text, P.ContentBottomMm, 0, 120);
        P.LogoOverLetterhead = LogoOverBox.IsChecked == true;
        P.FooterText = FooterBox.Text.Trim();
        P.Save();
    }

    private void PickImage(string target)
    {
        var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
        if (dlg.ShowDialog(Window.GetWindow(this)) != true) return;
        System.IO.Directory.CreateDirectory(PrintSettings.Folder);
        System.IO.File.Copy(dlg.FileName, target, overwrite: true);
        ShowImages();
    }

    private void OnChooseLogo(object sender, RoutedEventArgs e) => PickImage(PrintSettings.LogoFile);
    private void OnChooseLetterhead(object sender, RoutedEventArgs e) => PickImage(PrintSettings.LetterheadFile);
    private void OnRemoveLogo(object sender, RoutedEventArgs e) { System.IO.File.Delete(PrintSettings.LogoFile); ShowImages(); }
    private void OnRemoveLetterhead(object sender, RoutedEventArgs e) { System.IO.File.Delete(PrintSettings.LetterheadFile); ShowImages(); }

    private void ShowLastBackup() =>
        LastBackupText.Text = S.LastBackup is { } last ? Loc.T("L_Backup_Last", last.ToString("yyyy-MM-dd HH:mm")) : Loc.T("L_Backup_Never");

    private void OnSave(object sender, RoutedEventArgs e)
    {
        S.CompanyName = CompanyBox.Text.Trim();
        S.CurrencySymbol = CurrencyBox.Text.Trim().Length > 0 ? CurrencyBox.Text.Trim() : S.CurrencySymbol;
        S.BackupFolder = BackupFolderBox.Text.Trim().Length > 0 ? BackupFolderBox.Text.Trim() : S.BackupFolder;
        S.AutoBackupDays = ScheduleBox.SelectedValue is int days ? days : S.AutoBackupDays;
        S.KeepBackups = int.TryParse(KeepBox.Text, out var keep) && keep > 0 ? keep : S.KeepBackups;
        try
        {
            SettingsService.Instance.Save();
            SavePrinting();
            ToastHost.Show(Loc.T("L_Saved"), ToastKind.Success);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            ToastHost.Show(Loc.T("L_SaveFailed") + ex.Message, ToastKind.Danger);
        }
    }

    private void OnBrowse(object sender, RoutedEventArgs e)
    {
        var dlg = new Microsoft.Win32.OpenFolderDialog { InitialDirectory = BackupFolderBox.Text };
        if (dlg.ShowDialog(Window.GetWindow(this)) == true) BackupFolderBox.Text = dlg.FolderName;
    }

    private void OnBackupNow(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = BackupService.CreateBackup("Manual");
            ToastHost.Show(Loc.T("L_BackupDone", System.IO.Path.GetFileName(path)), ToastKind.Success);
            ShowLastBackup();
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            AppLog.Error("Backup.Manual", ex);
            ToastHost.Show(Loc.T("L_BackupFailed") + ex.Message, ToastKind.Danger);
        }
    }
}
