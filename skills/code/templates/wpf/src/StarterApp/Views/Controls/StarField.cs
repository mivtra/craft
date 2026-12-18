using System;
using System.Windows;
using System.Windows.Media;
using Spectrum.Ui.Theming;

namespace StarterApp.Views.Controls;

/// <summary>
/// خلفية الفضاء [DS-18] #9: أرضية منظورية تتقدّم ببطء وخط أوسط ذهبي ونجوم بيانات بالدرجات الأربع.
/// نسخة WPF من space.js: خفيفة (حتى 30 إطارًا في الثانية)، وكل لون من موارد الثيم فتتبعه.
///
/// تتوقف الحركة حين تُخفى النافذة أو تفقد التركيز، ويبقى إطار ساكن حين تُطفأ حركات ويندوز
/// (SystemParameters.ClientAreaAnimation)، ولا ترسم شيئًا في التباين العالي. بلا BlurEffect،
/// فلا تكلفة على بطاقة ولا على نافذة كبيرة.
/// </summary>
public sealed class StarField : FrameworkElement
{
    private const int StarCount = 110;
    private const double FrameMs = 1000.0 / 30.0;

    private readonly (double X, double Y, double Z, double Size, int Hue, double Speed, double Phase)[] _stars = new (double, double, double, double, int, double, double)[StarCount];
    private readonly DateTime _start = DateTime.UtcNow;
    private DateTime _lastFrame = DateTime.MinValue;
    private Color _grid, _accent;
    private Color[] _hues = Array.Empty<Color>();
    private bool _running;

    public StarField()
    {
        IsHitTestVisible = false;
        Focusable = false;
        uint seed = 7;
        double Next() { seed = seed * 1664525u + 1013904223u; return (seed >> 8) / (double)(1u << 24); }
        for (int i = 0; i < StarCount; i++)
            _stars[i] = (Next(), Next(), 0.25 + Next() * 0.75, 0.7 + Next() * 1.4, (int)(Next() * 4) % 4, 0.004 + Next() * 0.012, Next() * Math.PI * 2);
        Loaded += (_, _) => { ReadPalette(); Hook(); };
        Unloaded += (_, _) => Unhook();
        IsVisibleChanged += (_, _) => { if (IsVisible) Hook(); else Unhook(); };
    }

    private static bool Calm => HighContrast.IsApplied || SystemParameters.HighContrast;
    private static bool Animated => SystemParameters.ClientAreaAnimation && !Calm;

    private void ReadPalette()
    {
        Color Pick(string key, Color fallback) => TryFindResource(key) is SolidColorBrush b ? b.Color : fallback;
        _grid = Pick("DividerBrush", Colors.Gray);
        _accent = Pick("HueGold", Colors.Goldenrod);
        _hues = new[] { Pick("HueCyan", Colors.Cyan), Pick("HueViolet", Colors.MediumPurple), Pick("HueEmerald", Colors.MediumSpringGreen), Pick("HueGold", Colors.Goldenrod) };
        InvalidateVisual();
    }

    private void Hook()
    {
        if (_running || !Animated) { InvalidateVisual(); return; }
        _running = true;
        CompositionTarget.Rendering += OnRendering;
        if (Window.GetWindow(this) is { } window) { window.Deactivated += OnPause; window.Activated += OnResume; }
    }

    private void Unhook()
    {
        if (!_running) return;
        _running = false;
        CompositionTarget.Rendering -= OnRendering;
        if (Window.GetWindow(this) is { } window) { window.Deactivated -= OnPause; window.Activated -= OnResume; }
    }

    private void OnPause(object? s, EventArgs e) { if (_running) CompositionTarget.Rendering -= OnRendering; }
    private void OnResume(object? s, EventArgs e) { if (_running) { CompositionTarget.Rendering -= OnRendering; CompositionTarget.Rendering += OnRendering; } }

    private void OnRendering(object? sender, EventArgs e)
    {
        var now = DateTime.UtcNow;
        if ((now - _lastFrame).TotalMilliseconds < FrameMs) return;
        _lastFrame = now;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext dc)
    {
        double w = ActualWidth, h = ActualHeight;
        if (Calm || w < 8 || h < 8 || _hues.Length == 0) return;
        double t = Animated ? (DateTime.UtcNow - _start).TotalSeconds : 0;

        double horizon = Math.Min(h * 0.32, 420);
        double camera = h - horizon, vanish = w / 2;
        var gridPen = new Pen(new SolidColorBrush(_grid), 1); gridPen.Freeze();
        var accentPen = new Pen(new SolidColorBrush(_accent), 1.5); accentPen.Freeze();

        // خطوط عرضية تقترب ببطء وتخفت نحو الأفق.
        const double cell = 0.14, nearZ = 0.85;
        double drift = (t * 0.32) % 1;
        for (int j = 0; j < 160; j++)
        {
            double z = nearZ + (j - drift) * cell;
            if (z <= 0.05) continue;
            double y = horizon + camera / z;
            double gap = camera / z - camera / (z + cell);
            if (gap < 5) break;
            if (y > h + 4) continue;
            dc.PushOpacity(0.8 * Math.Clamp((gap - 5) / 25, 0, 1) * Math.Pow(Math.Clamp((y - horizon) / camera, 0, 1), 0.6));
            dc.DrawLine(gridPen, new Point(0, y), new Point(w, y));
            dc.Pop();
        }
        // خطوط طولية تتلاقى في نقطة التلاشي، والأوسط بلون التمييز.
        double reach = camera + 200;
        int span = (int)Math.Ceiling((w / 2) / (cell * reach)) + 1;
        for (int i = -span; i <= span; i++)
        {
            dc.PushOpacity(i == 0 ? 0.55 : 0.5);
            dc.DrawLine(i == 0 ? accentPen : gridPen, new Point(vanish, horizon), new Point(vanish + i * cell * reach, horizon + reach));
            dc.Pop();
        }
        // نجوم البيانات.
        foreach (var s in _stars)
        {
            double x = s.X * (w + 80) - 40;
            double yy = (s.Y - t * s.Speed) % 1; if (yy < 0) yy += 1;
            yy = yy * (h + 40) - 20;
            double a = (0.2 + 0.6 * s.Z) * (0.7 + 0.3 * Math.Sin(t * 1.7 + s.Phase));
            dc.PushOpacity(a);
            dc.DrawEllipse(new SolidColorBrush(_hues[s.Hue]), null, new Point(x, yy), s.Size * (0.6 + s.Z * 0.8), s.Size * (0.6 + s.Z * 0.8));
            dc.Pop();
        }
    }
}
