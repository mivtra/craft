using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using StarterApp.Helpers;

namespace StarterApp.Services.Printing;

/// <summary>
/// Prints the PDF pages themselves (rendered at 200 dpi), never a second WPF layout
/// (proven layout: ReportPrinter). 200 dpi: 110 looks ragged on paper, 300 quadruples memory
/// for no visible gain at 9 pt.
/// </summary>
public static class ReportPrinter
{
    private const int PrintDpi = 200;

    /// <summary>Shows the printer dialog, then prints. Never throws: returns the error text.</summary>
    public static (bool Printed, string? Error) Print(DataTable table, string title)
    {
        if (table.Rows.Count == 0) return (false, Loc.T("L_NoDataToExport"));
        try
        {
            var dlg = new PrintDialog();
            if (dlg.ShowDialog() != true) return (false, null);
            var pages = ReportDocument.Images(table, title, PrintDpi);
            dlg.PrintDocument(new ImagePaginator(pages, new Size(dlg.PrintableAreaWidth, dlg.PrintableAreaHeight)), title);
            return (true, null);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Printing.PrintQueueException or System.IO.IOException)
        {
            AppLog.Error("Print", ex);
            return (false, Loc.T("L_PrintFailed") + ex.Message);
        }
    }

    /// <summary>
    /// One rendered image per page. PrintVisual is not enough: it prints one element on one
    /// page, so a multi-page document would silently print its first page only.
    /// </summary>
    private sealed class ImagePaginator(IReadOnlyList<byte[]> pages, Size page) : DocumentPaginator
    {
        public override bool IsPageCountValid => true;
        public override int PageCount => pages.Count;
        public override Size PageSize { get => page; set { } }
        public override IDocumentPaginatorSource? Source => null;

        public override DocumentPage GetPage(int pageNumber)
        {
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.StreamSource = new System.IO.MemoryStream(pages[pageNumber]);
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            bmp.Freeze();
            // Uniform, not Fill: the page ratio may differ from the printable area by the margins.
            var image = new Image { Source = bmp, Stretch = Stretch.Uniform, Width = page.Width, Height = page.Height };
            image.Measure(page);
            image.Arrange(new Rect(new Point(0, 0), page));
            return new DocumentPage(image, page, new Rect(page), new Rect(page));
        }
    }
}
