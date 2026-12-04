using System;
using System.IO;

namespace StarterApp.Services;

/// <summary>
/// سجلّ الأخطاء اليومي في <c>AppInfo.DataFolder\Logs</c> [ENG-20]. لا يرمي أبداً: فشل
/// الكتابة في السجلّ لا يجوز أن يُخفي الخطأ الأصلي أو يُسقط البرنامج.
/// </summary>
public static class AppLog
{
    /// <summary>مجلّد السجلّ. قابل للتغيير في الاختبارات فلا تكتب في مجلّد المستخدم.</summary>
    public static string Folder { get; set; } = Path.Combine(AppInfo.DataFolder, "Logs");

    public static void Error(string source, Exception? ex) => Write("ERROR", source, ex?.ToString() ?? "(null)");

    public static void Info(string source, string message) => Write("INFO", source, message);

    private static void Write(string level, string source, string text)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            var file = Path.Combine(Folder, $"{AppInfo.FileName}-{DateTime.Now:yyyy-MM-dd}.log");
            File.AppendAllText(file, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {level} [{source}] {text}{Environment.NewLine}");
        }
        catch
        {
            // آخر خطّ: لا مكان آخر نكتب فيه.
        }
    }
}
