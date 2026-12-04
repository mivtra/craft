using System;
using System.IO;
using System.Text.Json;

namespace StarterApp.Services.Printing;

public enum LogoAlign { Start, Center, End }
public enum ImageFit { Center, Stretch }
public enum PaperKind { A4, A5, Letter, Legal }

/// <summary>
/// Print settings [PRT-2] (proven layout: Branding). Stored in the data folder so a backup
/// carries them. Images are kept as files beside it (logo.png, letterhead.png).
/// </summary>
public sealed class PrintSettings
{
    public PaperKind Paper { get; set; } = PaperKind.A4;
    public bool Landscape { get; set; }
    public double MarginMm { get; set; } = 15;

    /// <summary>Logo in the header band: height in mm (10–60), fit and alignment.</summary>
    public double LogoHeightMm { get; set; } = 22;
    public ImageFit LogoFit { get; set; } = ImageFit.Center;
    public LogoAlign LogoAlign { get; set; } = LogoAlign.Center;

    /// <summary>
    /// Letterhead: one full-page image drawn behind every page, edge to edge. Content is pushed
    /// into its empty area by the two offsets (margins, so every page honours them).
    /// </summary>
    public double ContentTopMm { get; set; } = 45;
    public double ContentBottomMm { get; set; } = 25;
    public ImageFit LetterheadFit { get; set; } = ImageFit.Center;
    /// <summary>Off: the letterhead carries its own header, so the logo is not printed twice.</summary>
    public bool LogoOverLetterhead { get; set; }

    /// <summary>Free footer line: address, phone, commercial registration.</summary>
    public string FooterText { get; set; } = "";

    public static string Folder => AppInfo.DataFolder;
    public static string LogoFile => Path.Combine(Folder, "logo.png");
    public static string LetterheadFile => Path.Combine(Folder, "letterhead.png");
    private static string SettingsFile => Path.Combine(Folder, "print.json");

    public byte[]? Logo => File.Exists(LogoFile) ? File.ReadAllBytes(LogoFile) : null;
    public byte[]? Letterhead => File.Exists(LetterheadFile) ? File.ReadAllBytes(LetterheadFile) : null;

    private static PrintSettings? _current;

    public static PrintSettings Current
    {
        get
        {
            if (_current is not null) return _current;
            try
            {
                _current = File.Exists(SettingsFile)
                    ? JsonSerializer.Deserialize<PrintSettings>(File.ReadAllText(SettingsFile)) ?? new()
                    : new();
            }
            catch (Exception ex) when (ex is JsonException or IOException)
            {
                AppLog.Error("Print.Load", ex);
                _current = new();
            }
            return _current;
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        var temp = SettingsFile + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, SettingsFile, overwrite: true);
    }
}
