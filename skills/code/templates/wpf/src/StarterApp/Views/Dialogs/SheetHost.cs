using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace StarterApp.Views.Dialogs;

/// <summary>
/// طبقة الحوارات داخل النافذة الرئيسية: كل حوار مفتوح طبقةٌ (خلفية معتمة + الحوار)
/// فوق ما قبلها، وما تحت الطبقة العليا معطَّل فلا يصله نقر ولا Enter ولا Esc.
///
/// الحركة: الخلفية تظهر تدريجياً، واللوحة الجانبية تنزلق من حافة النهاية، والبطاقة
/// الوسطى تكبر قليلاً من 96٪. الإغلاق بالعكس وأسرع [DS-6].
/// </summary>
public static class SheetHost
{
    private sealed record Layer(Grid Root, Border Backdrop, DialogBase Dialog);

    private static Grid? _overlay;
    private static UIElement[] _content = System.Array.Empty<UIElement>();
    private static readonly Stack<Layer> Layers = new();

    private static readonly Duration In = new(TimeSpan.FromMilliseconds(260));
    private static readonly Duration Out = new(TimeSpan.FromMilliseconds(160));
    private static readonly IEasingFunction EaseOut = new CubicEase { EasingMode = EasingMode.EaseOut };
    private static readonly IEasingFunction EaseIn = new CubicEase { EasingMode = EasingMode.EaseIn };

    /// <summary>لون القسم النشط — رأس الحوار يأخذه فيطابق الصفحة التي فتحته.</summary>
    public static Brush? ActiveHue { get; set; }

    /// <summary>أيقونة القسم النشط — لحوار لا يحدّد أيقونته.</summary>
    public static string? ActiveIcon { get; set; }

    /// <summary>النافذة الرئيسية ظاهرة وطبقتها مربوطة؛ وإلا يُعرض الحوار في نافذته.</summary>
    public static bool CanHost => _overlay is { IsLoaded: true } && Window.GetWindow(_overlay) is { IsVisible: true };

    public static bool IsOpen => Layers.Count > 0;

    /// <summary>تربطها النافذة الرئيسية بطبقتها وبمحتواها الذي يُعطَّل تحت الحوار.</summary>
    public static void Attach(Grid overlay, params UIElement[] content)
    {
        _overlay = overlay;
        _content = content;
        Layers.Clear();
        overlay.Children.Clear();
        overlay.Visibility = Visibility.Collapsed;
        overlay.PreviewKeyDown -= OnKey;
        overlay.PreviewKeyDown += OnKey;
    }

    private static void OnKey(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape || Layers.Count == 0) return;
        var top = Layers.Peek().Dialog;
        if (!top.CloseOnEscape) return;
        e.Handled = true;
        top.DialogResult = false;
    }

    public static void Open(DialogBase dialog)
    {
        var overlay = _overlay ?? throw new InvalidOperationException("SheetHost is not attached.");
        var sheet = dialog.Mode == DialogMode.Sheet;

        if (string.IsNullOrEmpty(dialog.Icon) && ActiveIcon is { Length: > 0 } icon) dialog.Icon = icon;
        var backdrop = new Border { Opacity = 0 };
        backdrop.SetResourceReference(Border.BackgroundProperty, "OverlayBrush");

        dialog.HorizontalAlignment = sheet ? HorizontalAlignment.Right : HorizontalAlignment.Center;
        dialog.VerticalAlignment = sheet ? VerticalAlignment.Stretch : VerticalAlignment.Center;
        if (sheet) dialog.ClearValue(FrameworkElement.HeightProperty);
        // الطبقة مطويّة قبل أول حوار فعرضها صفر: المقياس من حاويتها (النافذة).
        var host = overlay.Parent as FrameworkElement ?? overlay;
        dialog.MaxWidth = Math.Max(360, host.ActualWidth - (sheet ? 48 : 96));
        dialog.MaxHeight = sheet ? double.PositiveInfinity : Math.Max(240, host.ActualHeight - 64);
        dialog.Opacity = sheet ? 1 : 0;

        var root = new Grid();
        root.Children.Add(backdrop);
        root.Children.Add(dialog);

        if (Layers.Count > 0) Layers.Peek().Root.IsEnabled = false;
        else foreach (var c in _content) c.IsEnabled = false;

        Layers.Push(new Layer(root, backdrop, dialog));
        overlay.Children.Add(root);
        overlay.Visibility = Visibility.Visible;

        backdrop.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, In) { EasingFunction = EaseOut });
        if (sheet)
        {
            // يبدأ خارج الحافة: عرضه المطلوب أو ثلث النافذة إن لم يُعرف بعد.
            var from = double.IsNaN(dialog.Width) ? host.ActualWidth / 3 : Math.Min(dialog.Width, dialog.MaxWidth);
            var slide = new TranslateTransform(from, 0);
            dialog.RenderTransform = slide;
            slide.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(from, 0, In) { EasingFunction = EaseOut });
        }
        else
        {
            var scale = new ScaleTransform(0.96, 0.96);
            dialog.RenderTransformOrigin = new Point(0.5, 0.5);
            dialog.RenderTransform = scale;
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.96, 1, In) { EasingFunction = EaseOut });
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.96, 1, In) { EasingFunction = EaseOut });
            dialog.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, In));
        }

        // التركيز على أول حقل حين يكتمل البناء، لا على ما خلف الطبقة.
        dialog.Dispatcher.BeginInvoke(() =>
        {
            if (!dialog.IsKeyboardFocusWithin)
                dialog.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
        }, System.Windows.Threading.DispatcherPriority.Input);
    }

    public static void Close(DialogBase dialog, Action done)
    {
        if (_overlay is null || Layers.Count == 0 || !ReferenceEquals(Layers.Peek().Dialog, dialog))
        {
            done();
            return;
        }
        var layer = Layers.Pop();
        var overlay = _overlay;

        var fade = new DoubleAnimation(0, Out) { EasingFunction = EaseIn };
        fade.Completed += (_, _) =>
        {
            overlay.Children.Remove(layer.Root);
            layer.Root.Children.Clear();
            if (Layers.Count > 0) Layers.Peek().Root.IsEnabled = true;
            else
            {
                overlay.Visibility = Visibility.Collapsed;
                foreach (var c in _content) c.IsEnabled = true;
            }
            done();
        };
        layer.Backdrop.BeginAnimation(UIElement.OpacityProperty, fade);
        if (dialog.Mode == DialogMode.Sheet && dialog.RenderTransform is TranslateTransform slide)
            slide.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(dialog.ActualWidth, Out) { EasingFunction = EaseIn });
        else
            dialog.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, Out));
    }
}
