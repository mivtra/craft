using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.Input;

namespace StarterApp.Views.Dialogs;

/// <summary>كيف يظهر الحوار داخل النافذة.</summary>
public enum DialogMode
{
    /// <summary>لوحة جانبية بارتفاع النافذة تنزلق من حافة النهاية — للإضافة والتعديل والتفاصيل.</summary>
    Sheet,
    /// <summary>بطاقة في الوسط — للتأكيد والتنبيه.</summary>
    Center
}

/// <summary>
/// أساس كل حوار في المنتج: <b>لا نافذة منبثقة</b>. الحوار محتوى يُعرض داخل النافذة
/// الرئيسية فوق طبقة معتمة — لوحة جانبية للنماذج أو بطاقة وسطى للتأكيد — بحركة انزلاق
/// ناعمة، ويبقى المستخدم في سياق الشاشة التي فتحته.
///
/// الواجهة البرمجية نفسها التي كانت للنافذة (ShowDialog · DialogResult · Close · Title)
/// فلا يتغيّر من يستدعيه: ShowDialog يحجز تدفّق الشيفرة بإطار مرسِل متداخل كما تفعل
/// النافذة الشرطية، ويُرجع النتيجة بعد الإغلاق.
///
/// الرأس (أيقونة ملوّنة + عنوان + سطر فرعي + إغلاق) والتذييل (<see cref="Footer"/>) يرسمهما
/// القالب «DialogShell» في الأنماط؛ الحوار يقدّم جسمه وأزراره فقط.
/// </summary>
public class DialogBase : ContentControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(DialogBase), new PropertyMetadata(""));
    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(DialogBase));
    public static readonly DependencyProperty IconProperty =
        DependencyProperty.Register(nameof(Icon), typeof(string), typeof(DialogBase));
    public static readonly DependencyProperty FooterProperty =
        DependencyProperty.Register(nameof(Footer), typeof(object), typeof(DialogBase));
    public static readonly DependencyProperty ModeProperty =
        DependencyProperty.Register(nameof(Mode), typeof(DialogMode), typeof(DialogBase), new PropertyMetadata(DialogMode.Sheet));
    public static readonly DependencyProperty HueProperty =
        DependencyProperty.Register(nameof(Hue), typeof(Brush), typeof(DialogBase));
    public static readonly DependencyProperty BodyPaddingProperty =
        DependencyProperty.Register(nameof(BodyPadding), typeof(Thickness), typeof(DialogBase), new PropertyMetadata(new Thickness(24)));

    public static readonly DependencyProperty ScrollBodyProperty =
        DependencyProperty.Register(nameof(ScrollBody), typeof(bool), typeof(DialogBase), new PropertyMetadata(true));

    /// <summary>الجسم يُمرَّر؛ يُطفأ لحوار يملأ جدولُه الارتفاع ويُمرِّر نفسه.</summary>
    public bool ScrollBody { get => (bool)GetValue(ScrollBodyProperty); set => SetValue(ScrollBodyProperty, value); }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string? Icon { get => (string?)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public object? Footer { get => GetValue(FooterProperty); set => SetValue(FooterProperty, value); }
    public DialogMode Mode { get => (DialogMode)GetValue(ModeProperty); set => SetValue(ModeProperty, value); }
    /// <summary>لون الهوية لأيقونة الرأس؛ الافتراضي لون القسم النشط في الشريط.</summary>
    public Brush? Hue { get => (Brush?)GetValue(HueProperty); set => SetValue(HueProperty, value); }
    /// <summary>حشوة الجسم؛ صفر للحوارات التي يملأ جدولُها الجسمَ كلّه.</summary>
    public Thickness BodyPadding { get => (Thickness)GetValue(BodyPaddingProperty); set => SetValue(BodyPaddingProperty, value); }

    /// <summary>زرّ × في الرأس ومفتاح Esc.</summary>
    public ICommand CloseCommand { get; }

    /// <summary>إغلاق بـEsc؛ يُطفأ لحوار لا يُترك بلا جواب.</summary>
    public bool CloseOnEscape { get; set; } = true;

    // ── توافق مع واجهة النافذة السابقة: يقبلها الحوار ولا يحتاجها ──
    public Window? Owner { get; set; }
    public SizeToContent SizeToContent { get; set; }
    public WindowStartupLocation WindowStartupLocation { get; set; }

    public event EventHandler? Closed;

    private bool? _result;
    private DispatcherFrame? _frame;
    private Window? _window;
    private bool _closing;

    public DialogBase()
    {
        SetResourceReference(StyleProperty, "DialogShell");
        FlowDirection = Helpers.Loc.Flow;
        Focusable = false;
        CloseCommand = new RelayCommand(() => DialogResult = false);
        if (SheetHost.ActiveHue is { } hue) Hue = hue;
    }

    /// <summary>ضبطها يُغلق الحوار، كما في النافذة الشرطية.</summary>
    public bool? DialogResult
    {
        get => _result;
        set
        {
            _result = value;
            Close();
        }
    }

    /// <summary>يعرض الحوار ويحجز التدفّق حتى يُغلق، ثم يُرجع النتيجة.</summary>
    public bool? ShowDialog()
    {
        _result = null;
        _closing = false;
        if (!SheetHost.CanHost) return ShowInWindow();

        SheetHost.Open(this);
        _frame = new DispatcherFrame();
        Dispatcher.PushFrame(_frame);
        _frame = null;
        return _result;
    }

    public void Close()
    {
        if (_closing) return;
        _closing = true;
        if (_window is not null)
        {
            if (_window.IsVisible) _window.Close();
            return;
        }
        SheetHost.Close(this, () =>
        {
            if (_frame is not null) _frame.Continue = false;
            Closed?.Invoke(this, EventArgs.Empty);
        });
    }

    /// <summary>
    /// قبل ظهور النافذة الرئيسية (معالج أول تشغيل، رسالة أثناء الإقلاع) لا طبقة تستضيفه:
    /// يُعرض في نافذة صغيرة بالشكل نفسه.
    /// </summary>
    private bool? ShowInWindow()
    {
        Mode = DialogMode.Center;
        _window = new Window
        {
            Content = this,
            Title = Title,
            SizeToContent = SizeToContent.WidthAndHeight,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = Application.Current?.MainWindow is not { IsVisible: true },
            FlowDirection = Helpers.Loc.Flow,
            MaxHeight = SystemParameters.WorkArea.Height * 0.92
        };
        _window.SetResourceReference(Window.StyleProperty, "AppWindowStyle");
        _window.SetResourceReference(Window.BackgroundProperty, "BgLayer2Brush");
        if (Application.Current?.MainWindow is { IsVisible: true } owner && !ReferenceEquals(owner, _window)) _window.Owner = owner;
        _window.Closed += (_, _) =>
        {
            _window.Content = null;
            _window = null;
            Closed?.Invoke(this, EventArgs.Empty);
        };
        _window.ShowDialog();
        return _result;
    }

    /// <summary>كان رأس النافذة يُسحب؛ الحوار داخل البرنامج لا يُسحب. باقٍ لأن XAML قديماً يربطه.</summary>
    protected void OnDragHeader(object sender, MouseButtonEventArgs e) { }

    /// <summary>زرّ الحفظ: يُرجع نتيجة موجبة؛ التحقّق والحفظ في نموذج العرض.</summary>
    protected void OnAccept(object sender, RoutedEventArgs e) => DialogResult = true;

    /// <summary>زرّ الإلغاء.</summary>
    protected void OnCancelDialog(object sender, RoutedEventArgs e) => DialogResult = false;
}
