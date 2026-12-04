using System.Windows;
using System.Windows.Media;

namespace StarterApp.Helpers;

/// <summary>
/// خصائص مرفقة لعناصر التنقل في الشريط الجانبي.
/// <see cref="SectionProperty"/> يحمل مفتاح القسم المستهدف (Dashboard, Projects, …)
/// بينما تبقى خاصية Tag القياسية مخصّصة لرمز الأيقونة.
/// </summary>
public static class NavProps
{
    public static readonly DependencyProperty SectionProperty =
        DependencyProperty.RegisterAttached(
            "Section",
            typeof(string),
            typeof(NavProps),
            new PropertyMetadata(null));

    public static void SetSection(DependencyObject element, string? value)
        => element.SetValue(SectionProperty, value);

    public static string? GetSection(DependencyObject element)
        => (string?)element.GetValue(SectionProperty);

    /// <summary>
    /// الشريط مطويّ إلى أيقونات. موروث: يُضبط على حاوية الشريط فيصل كل بند وعنوان،
    /// وقوالبها تُخفي النصّ بمشغّل واحد بدل أن تُعدَّل عنصراً عنصراً.
    /// </summary>
    public static readonly DependencyProperty CollapsedProperty =
        DependencyProperty.RegisterAttached(
            "Collapsed",
            typeof(bool),
            typeof(NavProps),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

    public static void SetCollapsed(DependencyObject element, bool value) => element.SetValue(CollapsedProperty, value);

    public static bool GetCollapsed(DependencyObject element) => (bool)element.GetValue(CollapsedProperty);

    /// <summary>لون هوية المجموعة؛ موروث فيصل بنودها، ورأس الصفحة والحوار يأخذانه.</summary>
    public static readonly DependencyProperty HueProperty =
        DependencyProperty.RegisterAttached("Hue", typeof(Brush), typeof(NavProps),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

    public static void SetHue(DependencyObject element, Brush? value) => element.SetValue(HueProperty, value);
    public static Brush? GetHue(DependencyObject element) => (Brush?)element.GetValue(HueProperty);

    /// <summary>المجموعة مطويّة وفيها القسم المفتوح: نقطة بلونها تدلّ عليه [DS-4.1].</summary>
    public static readonly DependencyProperty HasActiveProperty =
        DependencyProperty.RegisterAttached("HasActive", typeof(bool), typeof(NavProps), new PropertyMetadata(false));

    public static void SetHasActive(DependencyObject element, bool value) => element.SetValue(HasActiveProperty, value);
    public static bool GetHasActive(DependencyObject element) => (bool)element.GetValue(HasActiveProperty);
}
