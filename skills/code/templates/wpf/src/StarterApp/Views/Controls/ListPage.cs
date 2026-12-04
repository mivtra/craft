using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using CommunityToolkit.Mvvm.Input;
using StarterApp.Helpers;

namespace StarterApp.Views.Controls;

/// <summary>
/// رأس الصفحة الموحّد [DS-4.5]: أيقونة القسم في مربّع بلون مجموعته + العنوان + سطر الحالة،
/// ثم زرّا التصدير (Excel وPDF) حين يكون في الصفحة جدول، ثم إجراءات الصفحة. الأيقونة واللون
/// يُؤخذان من بند الشريط النشط إن لم تُضبط، فلا تختلف الصفحة عن القسم الذي فتحها.
/// </summary>
public class PageHeader : Control
{
    public PageHeader()
    {
        ExportExcelCommand = new RelayCommand(() => PageExport.Export(Scope(), Title, pdf: false));
        ExportPdfCommand = new RelayCommand(() => PageExport.Export(Scope(), Title, pdf: true));
        PrintCommand = new RelayCommand(() => PageExport.Print(Scope(), Title));
        Loaded += (_, _) => PageIcon.Fill(this, IconProperty, HueProperty);
    }

    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(nameof(Icon), typeof(string), typeof(PageHeader));
    public static readonly DependencyProperty HueProperty = DependencyProperty.Register(nameof(Hue), typeof(Brush), typeof(PageHeader));
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(PageHeader));
    public static readonly DependencyProperty SubtitleProperty = DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(PageHeader));
    public static readonly DependencyProperty ActionsProperty = DependencyProperty.Register(nameof(Actions), typeof(object), typeof(PageHeader));
    public static readonly DependencyProperty CanExportProperty = DependencyProperty.Register(nameof(CanExport), typeof(bool), typeof(PageHeader), new PropertyMetadata(false));

    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Brush? Hue { get => (Brush?)GetValue(HueProperty); set => SetValue(HueProperty, value); }
    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public object? Actions { get => GetValue(ActionsProperty); set => SetValue(ActionsProperty, value); }
    /// <summary>يُظهر زرّي Excel وPDF لجدول الصفحة.</summary>
    public bool CanExport { get => (bool)GetValue(CanExportProperty); set => SetValue(CanExportProperty, value); }

    public ICommand ExportExcelCommand { get; }
    public ICommand ExportPdfCommand { get; }
    public ICommand PrintCommand { get; }

    /// <summary>الجدول يُبحث عنه في الصفحة كلّها لا في الرأس.</summary>
    private DependencyObject Scope()
    {
        DependencyObject current = this;
        while (VisualTreeHelper.GetParent(current) is { } parent)
        {
            if (parent is UserControl) return parent;
            current = parent;
        }
        return current;
    }
}

/// <summary>
/// قاعدة كل شاشة قائمة [W7]: رأس + شريط أدوات (بحث وفلاتر) + جدول + حالة فارغة بأيقونة
/// وسطر وإجراء [DS-9.3]. التصدير مفعَّل افتراضياً. الشاشة تعرّف أعمدتها وأوامرها فقط.
/// </summary>
public class ListPage : ContentControl
{
    public ListPage() => Loaded += (_, _) => PageIcon.Fill(this, IconProperty, HueProperty);

    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(nameof(Icon), typeof(string), typeof(ListPage));
    public static readonly DependencyProperty HueProperty = DependencyProperty.Register(nameof(Hue), typeof(Brush), typeof(ListPage));
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(ListPage));
    public static readonly DependencyProperty SubtitleProperty = DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(ListPage));
    public static readonly DependencyProperty HeaderActionsProperty = DependencyProperty.Register(nameof(HeaderActions), typeof(object), typeof(ListPage));
    public static readonly DependencyProperty ToolbarProperty = DependencyProperty.Register(nameof(Toolbar), typeof(object), typeof(ListPage));
    public static readonly DependencyProperty EmptyTextProperty = DependencyProperty.Register(nameof(EmptyText), typeof(string), typeof(ListPage));
    public static readonly DependencyProperty EmptyActionCommandProperty = DependencyProperty.Register(nameof(EmptyActionCommand), typeof(ICommand), typeof(ListPage));
    public static readonly DependencyProperty EmptyActionLabelProperty = DependencyProperty.Register(nameof(EmptyActionLabel), typeof(object), typeof(ListPage));
    public static readonly DependencyProperty CanExportProperty = DependencyProperty.Register(nameof(CanExport), typeof(bool), typeof(ListPage), new PropertyMetadata(true));

    /// <summary>عدد الصفوف المعروضة؛ صفر يُظهر الحالة الفارغة، و-1 (الافتراضي) لا يُظهرها أبداً.</summary>
    public static readonly DependencyProperty ItemCountProperty = DependencyProperty.Register(
        nameof(ItemCount), typeof(int), typeof(ListPage),
        new PropertyMetadata(-1, (d, e) => d.SetValue(IsEmptyPropertyKey, (int)e.NewValue == 0)));

    private static readonly DependencyPropertyKey IsEmptyPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(IsEmpty), typeof(bool), typeof(ListPage), new PropertyMetadata(false));
    public static readonly DependencyProperty IsEmptyProperty = IsEmptyPropertyKey.DependencyProperty;

    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public Brush? Hue { get => (Brush?)GetValue(HueProperty); set => SetValue(HueProperty, value); }
    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public object? HeaderActions { get => GetValue(HeaderActionsProperty); set => SetValue(HeaderActionsProperty, value); }
    public object? Toolbar { get => GetValue(ToolbarProperty); set => SetValue(ToolbarProperty, value); }
    public string? EmptyText { get => (string?)GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }
    public ICommand? EmptyActionCommand { get => (ICommand?)GetValue(EmptyActionCommandProperty); set => SetValue(EmptyActionCommandProperty, value); }
    public object? EmptyActionLabel { get => GetValue(EmptyActionLabelProperty); set => SetValue(EmptyActionLabelProperty, value); }
    public bool CanExport { get => (bool)GetValue(CanExportProperty); set => SetValue(CanExportProperty, value); }
    public int ItemCount { get => (int)GetValue(ItemCountProperty); set => SetValue(ItemCountProperty, value); }
    public bool IsEmpty => (bool)GetValue(IsEmptyProperty);
}

internal static class PageIcon
{
    /// <summary>أيقونة القسم النشط ولونه من الشريط حين لا تضبطهما الصفحة.</summary>
    public static void Fill(DependencyObject target, DependencyProperty iconProperty, DependencyProperty hueProperty)
    {
        if (Window.GetWindow(target) is not MainWindow main) return;
        if (string.IsNullOrEmpty(target.GetValue(iconProperty) as string) && main.CurrentIcon is { Length: > 0 } icon)
            target.SetCurrentValue(iconProperty, icon);
        if (target.GetValue(hueProperty) is null && main.CurrentHue is { } hue)
            target.SetCurrentValue(hueProperty, hue);
    }
}
