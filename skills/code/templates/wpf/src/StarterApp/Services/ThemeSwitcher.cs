using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Spectrum.Ui.Theming;

namespace StarterApp.Services;

/// <summary>
/// تبديل الثيم فوراً بلا إعادة تشغيل .
///
/// الأنماط تقرأ الألوان بـStaticResource فتُختم عليها عند أول استعمال؛ لذلك لا يكفي
/// تبديل رمز. التبديل يبني قواميس البرنامج من مصادرها من جديد (الثيم ثم الأنماط) بالألوان
/// الجديدة، ثم تُبنى النافذة الرئيسية من جديد مكان القديمة بالحجم والقسم نفسيهما — فتظهر
/// كأنها تلوّنت في مكانها.
///
/// ويُلوَّن شريط عنوان ويندوز مع الثيم في الاتجاهين (DarkCaption في Shared يلوّنه داكناً فقط).
/// </summary>
public static class ThemeSwitcher
{
    private static readonly Uri[] Sources =
    {
        new("pack://application:,,,/Spectrum.Ui;component/Themes/Spectrum/AppTheme.xaml", UriKind.Absolute),
        new("pack://application:,,,/Themes/AppStyles.xaml", UriKind.Absolute),
        new("pack://application:,,,/Themes/Compat.xaml", UriKind.Absolute),
        new("pack://application:,,,/Assets/Brand.xaml", UriKind.Absolute),
    };

    public static bool IsLight { get; private set; }

    /// <summary>التباين العالي يملك ألوانه: لا تبديل فوقه.</summary>
    public static bool CanSwitch => !HighContrast.IsApplied && !SystemParameters.HighContrast;

    private static bool _captionHooked;

    /// <summary>عند الإقلاع قبل أول نافذة: القواميس المحمَّلة من App.xaml تُلوَّن بالثيم المحفوظ.</summary>
    public static void Initialize(Application app, bool light)
    {
        IsLight = light && CanSwitch;
        if (IsLight) ApplyPalette(app.Resources);
        if (!_captionHooked)
        {
            _captionHooked = true;
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
                new RoutedEventHandler((sender, _) => PaintCaption((Window)sender)));
        }
    }

    /// <summary>يبني القواميس بالثيم المطلوب. النوافذ المفتوحة تُبنى من جديد بعده.</summary>
    public static void Switch(Application app, bool light)
    {
        if (!CanSwitch) return;
        var merged = app.Resources.MergedDictionaries;
        var lang = merged.LastOrDefault(d => d.Source?.ToString().Contains("/Lang/") == true);
        merged.Clear();
        foreach (var source in Sources)
        {
            var dictionary = new ResourceDictionary { Source = source };
            if (light && source == Sources[0]) ApplyPalette(dictionary);
            merged.Add(dictionary);
        }
        if (lang is not null) merged.Add(lang);
        IsLight = light;
        ThemePreference.Select(light ? AppTheme.Light : AppTheme.Dark);
    }

    /// <summary>ألوان الفاتح من Shared تُكتب فوق رموز الداكن في القاموس وكل ما يدمجه.</summary>
    private static void ApplyPalette(ResourceDictionary root)
    {
        var values = new Dictionary<object, object>();
        foreach (var (token, hex) in LightTheme.Palette)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            values[token + "Color"] = color;
            values[token + "Brush"] = brush;
        }
        foreach (var dictionary in Walk(root).ToList())
            foreach (var key in dictionary.Keys.Cast<object>().ToList())
                if (values.TryGetValue(key, out var value)) dictionary[key] = value;
    }

    private static IEnumerable<ResourceDictionary> Walk(ResourceDictionary root)
    {
        yield return root;
        foreach (var child in root.MergedDictionaries)
            foreach (var d in Walk(child))
                yield return d;
    }

    // ── شريط العنوان ──

    private const int DwmaUseImmersiveDarkMode = 20;
    private const int DwmaCaptionColor = 35;
    private const int DwmaTextColor = 36;
    private const int DwmColorDefault = unchecked((int)0xFFFFFFFF);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    public static void PaintCaption(Window window)
    {
        if (!CanSwitch) return;
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero) return;
        int dark = IsLight ? 0 : 1;
        int caption = DwmColorDefault, text = DwmColorDefault;
        if (!IsLight && Application.Current?.TryFindResource("BgLayer1Color") is Color bg)
        {
            caption = (bg.B << 16) | (bg.G << 8) | bg.R;
            text = 0x00F0F0F0;
        }
        try
        {
            DwmSetWindowAttribute(hwnd, DwmaUseImmersiveDarkMode, ref dark, sizeof(int));
            DwmSetWindowAttribute(hwnd, DwmaCaptionColor, ref caption, sizeof(int));
            DwmSetWindowAttribute(hwnd, DwmaTextColor, ref text, sizeof(int));
        }
        catch (DllNotFoundException) { /* ويندوز قديم بلا هذه الخاصية: الإطار الافتراضي */ }
    }
}
