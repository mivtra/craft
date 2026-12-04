using System.Windows;

namespace StarterApp.Helpers;

/// <summary>
/// الترجمة من الكود — تقرأ من نفس قاموس الموارد الذي يستعمله XAML عبر DynamicResource،
/// فلا يوجد مصدران للنصوص. تُستعمل حيث لا يصلح XAML: رسائل التحقّق والإشعارات.
///
/// مفقود المفتاح يُرجع المفتاح نفسه لا استثناء — نصّ إنجليزي غريب أهون من انهيار
/// التطبيق، ويكشف المفتاح الناقص فوراً أثناء التجربة.
/// </summary>
public static class Loc
{
    public static string T(string key)
        => Application.Current?.TryFindResource(key) as string ?? key;

    /// <summary>ترجمة مع وسائط تنسيق: Loc.T("Msg.Deleted", name)</summary>
    public static string T(string key, params object?[] args)
    {
        var text = T(key);
        if (args is { Length: > 0 })
        {
            try { return string.Format(text, args); } catch { /* تنسيق غير مطابق — نُرجع النص كما هو */ }
        }
        return text;
    }

    /// <summary>اتجاه الواجهة الحالي حسب اللغة المُحمّلة.</summary>
    public static FlowDirection Flow
        => Application.Current?.TryFindResource("AppFlow") is FlowDirection f ? f : FlowDirection.RightToLeft;

    /// <summary>الواجهة بالعربية الآن (لغة السندات والأذون المطبوعة تتبعها).</summary>
    public static bool IsArabic => Flow == FlowDirection.RightToLeft;
}
