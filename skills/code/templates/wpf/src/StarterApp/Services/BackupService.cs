using System;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace StarterApp.Services;

/// <summary>
/// Backups [PRD-3]: a zip of the data folder (settings + data, never the backups or logs),
/// by hand from Settings or automatically on the chosen schedule, keeping the newest N.
/// A product with a database server replaces <see cref="CreateBackup"/> with a dump of it.
/// </summary>
public static class BackupService
{
    private static AppSettings S => SettingsService.Instance.Current;

    public static bool IsDue(DateTime now) =>
        S.AutoBackupDays > 0 && (S.LastBackup is null || now - S.LastBackup.Value >= TimeSpan.FromDays(S.AutoBackupDays));

    public static string CreateBackup(string reason)
    {
        Directory.CreateDirectory(S.BackupFolder);
        var path = Path.Combine(S.BackupFolder, $"{AppInfo.FileName}-{DateTime.Now:yyyyMMdd-HHmmss}-{reason}.zip");
        var temp = path + ".tmp";
        using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
        {
            var root = AppInfo.DataFolder;
            foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
            {
                var rel = Path.GetRelativePath(root, file);
                if (rel.StartsWith("Backups", StringComparison.OrdinalIgnoreCase) ||
                    rel.StartsWith("Logs", StringComparison.OrdinalIgnoreCase) ||
                    file.StartsWith(S.BackupFolder, StringComparison.OrdinalIgnoreCase)) continue;
                zip.CreateEntryFromFile(file, rel, CompressionLevel.Optimal);
            }
        }
        File.Move(temp, path, overwrite: true);
        S.LastBackup = DateTime.Now;
        SettingsService.Instance.Save();
        Prune();
        AppLog.Info("Backup", path);
        return path;
    }

    private static void Prune()
    {
        var old = new DirectoryInfo(S.BackupFolder).GetFiles($"{AppInfo.FileName}-*.zip")
            .OrderByDescending(f => f.CreationTimeUtc).Skip(Math.Max(1, S.KeepBackups));
        foreach (var f in old)
            try { f.Delete(); } catch (IOException) { }
    }
}
