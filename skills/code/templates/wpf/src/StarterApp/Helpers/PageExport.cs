using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using StarterApp.Services;

namespace StarterApp.Helpers;

/// <summary>
/// Excel / PDF export of the page's table — two buttons in every table page header
/// (never permanent export icons in the top bar). The table is the first DataGrid on the
/// page and the file is named after the page title.
/// </summary>
public static class PageExport
{
    public static void Export(DependencyObject? scope, string? title, bool pdf)
    {
        title = string.IsNullOrWhiteSpace(title) ? Loc.T("L_Data") : title!;
        var grid = GridExport.FindGrid(scope);
        if (grid is null)
        {
            ToastHost.Show(Loc.T("L_NoTableHere"), ToastKind.Info);
            return;
        }
        var table = GridExport.ToDataTable(grid);
        if (table.Rows.Count == 0)
        {
            ToastHost.Show(Loc.T("L_NoDataToExport"), ToastKind.Info);
            return;
        }

        var dlg = new Microsoft.Win32.SaveFileDialog
        {
            Filter = pdf ? "PDF (*.pdf)|*.pdf" : "Excel (*.xlsx)|*.xlsx",
            FileName = $"{SafeName(title)}-{DateTime.Now:yyyyMMdd}.{(pdf ? "pdf" : "xlsx")}"
        };
        if (dlg.ShowDialog(Application.Current.MainWindow) != true) return;

        try
        {
            if (pdf) ToPdf(table, title, dlg.FileName);
            else ToExcel(table, title, dlg.FileName);
            ToastHost.Show(Loc.T(pdf ? "L_ExportedPdf" : "L_ExportedExcel"), ToastKind.Success);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            AppLog.Error("Page.Export", ex);
            ToastHost.Show(Loc.T("L_ExportFailed") + ex.Message, ToastKind.Danger);
        }
    }

    private static void ToExcel(DataTable table, string title, string path)
    {
        using var book = new XLWorkbook();
        var sheet = book.Worksheets.Add(table, SafeSheet(title));
        sheet.RightToLeft = Loc.IsArabic;
        sheet.Columns().AdjustToContents();
        book.SaveAs(path);
    }

    private static void ToPdf(DataTable table, string title, string path) =>
        Services.Printing.ReportDocument.Build(table, title).GeneratePdf(path);

    /// <summary>Prints the page's table — the same pages as the PDF [PRT-1].</summary>
    public static void Print(DependencyObject? scope, string? title)
    {
        title = string.IsNullOrWhiteSpace(title) ? Loc.T("L_Data") : title!;
        if (GridExport.FindGrid(scope) is not { } grid)
        {
            ToastHost.Show(Loc.T("L_NoTableHere"), ToastKind.Info);
            return;
        }
        var (printed, error) = Services.Printing.ReportPrinter.Print(GridExport.ToDataTable(grid), title);
        if (error is not null) ToastHost.Show(error, ToastKind.Danger);
        else if (printed) ToastHost.Show(Loc.T("L_Printed"), ToastKind.Success);
    }

    private static string SafeName(string name)
    {
        foreach (var ch in Path.GetInvalidFileNameChars()) name = name.Replace(ch, '_');
        return name.Trim();
    }

    private static string SafeSheet(string name)
    {
        var clean = new string(name.Where(c => !"[]*?/\\:".Contains(c)).ToArray()).Trim();
        return clean.Length > 31 ? clean[..31] : clean.Length == 0 ? "Data" : clean;
    }
}
