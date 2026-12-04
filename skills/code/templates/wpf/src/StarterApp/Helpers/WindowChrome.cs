using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace StarterApp.Helpers;

/// <summary>
/// يلوّن شريط العنوان الأصلي لنظام ويندوز بلون هوية التطبيق (ويندوز 11+).
/// نستعمل الإطار الأصلي — لا إطار مخصّص — فتحصل النافذة على ظلّ وحدّ النظام،
/// ويأتي "رأس النافذة الملوّن" من DWM دون كسر سلوكيات ويندوز الأصلية.
/// على الأنظمة الأقدم تفشل الاستدعاءات بهدوء وتبقى الترويسة الافتراضية.
/// </summary>
public static class WindowChrome
{
    private const int DWMWA_CAPTION_COLOR = 35;
    private const int DWMWA_TEXT_COLOR = 36;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    public static void ApplyAccentCaption(Window window)
    {
        if (window == null) return;

        var helper = new WindowInteropHelper(window);
        if (helper.Handle != IntPtr.Zero) Apply(helper.Handle);
        else window.SourceInitialized += (_, _) => Apply(new WindowInteropHelper(window).Handle);
    }

    private static void Apply(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return;
        int caption = ToBgr(GetColor("AccentColor", Color.FromRgb(0x25, 0x63, 0xEB)));
        int text = ToBgr(Colors.White);
        try
        {
            DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref caption, sizeof(int));
            DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref text, sizeof(int));
        }
        catch { /* أنظمة أقدم من ويندوز 11 — تُترك الترويسة الافتراضية */ }
    }

    private static Color GetColor(string key, Color fallback)
        => Application.Current?.TryFindResource(key) is Color c ? c : fallback;

    // DWM يتوقّع 0x00BBGGRR
    private static int ToBgr(Color c) => c.R | (c.G << 8) | (c.B << 16);
}
