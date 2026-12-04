using System;
using System.IO;
using System.Text.Json;

namespace StarterApp.Services;

public enum AppLanguage { System, Arabic, English }

/// <summary>Everything the user can configure. Nothing here is hard-coded elsewhere.</summary>
public sealed class AppSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.System;
    public string CompanyName { get; set; } = "";
    public string CurrencySymbol { get; set; } = "ر.س";
    public bool SidebarCollapsed { get; set; }
    public string BackupFolder { get; set; } = Path.Combine(AppInfo.DataFolder, "Backups");
    /// <summary>Automatic backup: 0 = off, 1 = daily, 7 = weekly.</summary>
    public int AutoBackupDays { get; set; } = 1;
    public int KeepBackups { get; set; } = 14;
    public DateTime? LastBackup { get; set; }
}

/// <summary>Settings in <c>DataFolder\settings.json</c>; a corrupt file falls back to defaults and is kept aside.</summary>
public sealed class SettingsService
{
    public static SettingsService Instance { get; } = new();

    private readonly string _file = Path.Combine(AppInfo.DataFolder, "settings.json");
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public AppSettings Current { get; private set; } = new();

    private SettingsService()
    {
        Directory.CreateDirectory(AppInfo.DataFolder);
        if (!File.Exists(_file)) return;
        try
        {
            Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_file)) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            AppLog.Error("Settings.Load", ex);
            try { File.Copy(_file, _file + ".corrupt", overwrite: true); } catch (IOException) { }
            Current = new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            var temp = _file + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(Current, Json));
            File.Move(temp, _file, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLog.Error("Settings.Save", ex);
            throw;
        }
    }
}
