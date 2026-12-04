using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace StarterApp.Helpers;

public enum ToastKind
{
    Info,
    Success,
    Warning,
    Danger
}

/// <summary>
/// نظام الإشعارات المنبثقة (Toast) - يظهر في الزاوية السفلية
/// </summary>
public static class ToastHost
{
    private static Panel? _host;

    public static void Initialize(Panel host)
    {
        _host = host;
    }

    public static void Show(string message, ToastKind kind = ToastKind.Info, int durationMs = 3500)
    {
        if (_host == null) return;
        if (Application.Current?.Dispatcher == null) return;

        Application.Current.Dispatcher.Invoke(() =>
        {
            try
            {
                var border = BuildToast(message, kind);
                _host.Children.Add(border);
                AnimateIn(border);

                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(durationMs) };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    AnimateOut(border);
                };
                timer.Start();
            }
            catch { }
        });
    }

    private static Border BuildToast(string message, ToastKind kind)
    {
        var key = kind switch
        {
            ToastKind.Success => "ToastSuccess",
            ToastKind.Warning => "ToastWarning",
            ToastKind.Danger => "ToastDanger",
            _ => "ToastInfo"
        };
        var app = Application.Current;
        var border = new Border
        {
            Style = (Style)(app?.TryFindResource(key) ?? app?.TryFindResource("ToastInfo")!)
        };
        border.Margin = new Thickness(0, 8, 0, 0);

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var icon = new TextBlock
        {
            FontFamily = (System.Windows.Media.FontFamily)(app?.TryFindResource("IconFont")!),
            FontSize = 18,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 10, 0),
            Text = kind switch
            {
                ToastKind.Success => "",
                ToastKind.Warning => "",
                ToastKind.Danger => "",
                _ => ""
            },
            Foreground = (System.Windows.Media.Brush)(app?.TryFindResource(kind switch
            {
                ToastKind.Success => "SuccessBrush",
                ToastKind.Warning => "NoticeBrush",
                ToastKind.Danger => "NegativeTextBrush",
                _ => "AccentTextBrush"
            })!)
        };
        Grid.SetColumn(icon, 0);
        grid.Children.Add(icon);

        var text = new TextBlock
        {
            Text = message,
            FontFamily = (System.Windows.Media.FontFamily)(app?.TryFindResource("AppFont")!),
            FontSize = 13,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = (System.Windows.Media.Brush)(app?.TryFindResource("TextBrush")!)
        };
        Grid.SetColumn(text, 1);
        grid.Children.Add(text);

        border.Child = grid;
        return border;
    }

    private static void AnimateIn(FrameworkElement element)
    {
        element.Opacity = 0;
        var transform = new System.Windows.Media.TranslateTransform();
        element.RenderTransform = transform;
        var anim = new DoubleAnimation(-40, 0, TimeSpan.FromMilliseconds(250))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250));
        transform.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, anim);
        element.BeginAnimation(UIElement.OpacityProperty, fade);
    }

    private static void AnimateOut(FrameworkElement element)
    {
        var fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
        var slide = new DoubleAnimation(0, 40, TimeSpan.FromMilliseconds(300));
        var transform = (System.Windows.Media.TranslateTransform)element.RenderTransform;
        fade.Completed += (s, e) =>
        {
            try { _host?.Children.Remove(element); } catch { }
        };
        element.BeginAnimation(UIElement.OpacityProperty, fade);
        transform.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty, slide);
    }
}
