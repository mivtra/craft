using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace StarterApp.Helpers;

/// <summary>
/// Verification mode [DS-13]: with <c>STARTERAPP_SNAPSHOT=&lt;folder&gt;</c> the app renders every
/// section to <c>&lt;section&gt;.png</c> from its own visual tree, then exits. It works when the
/// window is covered or off screen, where an outside capture can come out blank. Pair it with
/// <c>STARTERAPP_DATA_DIR</c> so it runs on a copy of the data. Unset, it does nothing.
/// </summary>
public static class Snapshot
{
    public static string? Folder =>
        Environment.GetEnvironmentVariable(AppInfo.FileName.ToUpperInvariant() + "_SNAPSHOT") is { Length: > 0 } f ? f : null;

    public static async Task RunAsync(Views.MainWindow window, params string[] sections)
    {
        if (Folder is not { } folder) return;
        Directory.CreateDirectory(folder);
        var suffix = (Loc.IsArabic ? "ar" : "en") + "-" + (Services.ThemeSwitcher.IsLight ? "light" : "dark");
        foreach (var section in sections)
        {
            window.NavigateToSection(section);
            await Task.Delay(900);
            Save((FrameworkElement)window.Content, Path.Combine(folder, $"{section}-{suffix}.png"));
            // Every tab of a tabbed page (Settings) gets its own picture.
            if (Find<System.Windows.Controls.TabControl>((DependencyObject)window.Content) is { } tabs)
                for (var i = 1; i < tabs.Items.Count; i++)
                {
                    tabs.SelectedIndex = i;
                    await Task.Delay(500);
                    Save((FrameworkElement)window.Content, Path.Combine(folder, $"{section}-tab{i}-{suffix}.png"));
                }
            // The printable report of the page's table: the same pages the printer gets [PRT-1].
            if (GridExport.FindGrid((DependencyObject)window.Content) is { } grid)
            {
                var pdf = Services.Printing.ReportDocument.Build(GridExport.ToDataTable(grid), section);
                QuestPDF.Fluent.GenerateExtensions.GeneratePdf(pdf, Path.Combine(folder, $"{section}-{suffix}.pdf"));
            }
        }
        // In-window dialogs: a side sheet (form) and a centered card (About).
        Dialog(window, new Views.Dialogs.ItemDialog(new Services.Item()), Path.Combine(folder, $"ItemDialog-{suffix}.png"));
        Dialog(window, new Views.Dialogs.AboutWindow(), Path.Combine(folder, $"About-{suffix}.png"));
        Application.Current.Shutdown();
    }

    private static void Dialog(Views.MainWindow window, Views.Dialogs.DialogBase dialog, string path)
    {
        _ = Task.Delay(900).ContinueWith(_ => window.Dispatcher.Invoke(() =>
        {
            Save((FrameworkElement)window.Content, path);
            dialog.DialogResult = false;
        }));
        dialog.ShowDialog();
    }

    private static T? Find<T>(DependencyObject root) where T : DependencyObject
    {
        if (root is T hit) return hit;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            if (Find<T>(VisualTreeHelper.GetChild(root, i)) is { } found) return found;
        return null;
    }

    public static void Save(FrameworkElement element, string path)
    {
        var dpi = VisualTreeHelper.GetDpi(element);
        var bitmap = new RenderTargetBitmap(
            (int)Math.Ceiling(element.ActualWidth * dpi.DpiScaleX), (int)Math.Ceiling(element.ActualHeight * dpi.DpiScaleY),
            dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            // A VisualBrush of a right-to-left element paints mirrored: flip it back.
            if (element.FlowDirection == FlowDirection.RightToLeft)
                dc.PushTransform(new ScaleTransform(-1, 1, element.ActualWidth / 2, 0));
            var area = new Rect(0, 0, element.ActualWidth, element.ActualHeight);
            // Absolute viewbox: shadows that spill past the edges must not rescale the picture.
            var brush = new VisualBrush(element) { Stretch = Stretch.None, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = area,
                AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top };
            dc.DrawRectangle(brush, null, area);
        }
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}
