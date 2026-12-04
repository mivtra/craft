using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using StarterApp.Helpers;
using PageUnit = QuestPDF.Infrastructure.Unit;

namespace StarterApp.Services.Printing;

/// <summary>
/// The one printable layout [PRT-1] (proven layout: PdfReport). Preview, printer and exported
/// file are the same PDF pages — a second layout drawn for the printer drifts at the first edit.
/// Header band: logo or company name, title, date. Footer: free text + "page X of Y".
/// </summary>
public static class ReportDocument
{
    private const string Font = "Cairo";
    private const string LineColor = "#D9D9D9";
    private static bool _fontsRegistered;

    /// <summary>Cairo is embedded in the app, not installed: register it with QuestPDF once.</summary>
    private static void EnsureFonts()
    {
        if (_fontsRegistered) return;
        _fontsRegistered = true;
        QuestPDF.Settings.License = LicenseType.Community;
        foreach (var file in new[] { "Cairo-Regular.ttf", "Cairo-SemiBold.ttf", "Cairo-Bold.ttf" })
        {
            var info = Application.GetResourceStream(new Uri($"pack://application:,,,/Assets/Fonts/{file}"));
            if (info is null) continue;
            using var stream = info.Stream;
            QuestPDF.Drawing.FontManager.RegisterFont(stream);
        }
    }

    public static Document Build(DataTable table, string title)
    {
        EnsureFonts();
        var s = PrintSettings.Current;
        var logo = s.Logo;
        var letterhead = s.Letterhead;
        var company = SettingsService.Instance.Current.CompanyName;
        var rtl = Loc.IsArabic;
        var wide = s.Landscape || table.Columns.Count > 6;

        return Document.Create(doc => doc.Page(page =>
        {
            var size = s.Paper switch
            {
                PaperKind.A5 => PageSizes.A5,
                PaperKind.Letter => PageSizes.Letter,
                PaperKind.Legal => PageSizes.Legal,
                _ => PageSizes.A4,
            };
            page.Size(wide ? size.Landscape() : size);
            page.DefaultTextStyle(t => t.FontFamily(Font).FontSize(9));
            if (rtl) page.ContentFromRightToLeft();

            // Letterhead behind the margins, edge to edge; its offsets become margins so every
            // page (not just the first) sits inside its empty area.
            if (letterhead is not null)
            {
                if (s.LetterheadFit == ImageFit.Stretch) page.Background().Image(letterhead).FitUnproportionally();
                else page.Background().AlignCenter().AlignMiddle().Image(letterhead).FitArea();
                page.MarginHorizontal((float)s.MarginMm, PageUnit.Millimetre);
                page.MarginTop((float)Math.Max(s.MarginMm, s.ContentTopMm), PageUnit.Millimetre);
                page.MarginBottom((float)Math.Max(s.MarginMm, s.ContentBottomMm), PageUnit.Millimetre);
            }
            else page.Margin((float)s.MarginMm, PageUnit.Millimetre);

            page.Header().Column(col =>
            {
                var ownHeader = letterhead is null || s.LogoOverLetterhead;
                if (ownHeader && logo is not null)
                {
                    var slot = col.Item().Height((float)s.LogoHeightMm, PageUnit.Millimetre);
                    if (s.LogoFit == ImageFit.Stretch) slot.Image(logo).FitUnproportionally();
                    else
                    {
                        // QuestPDF alignment is physical: start/end follow the reading direction here.
                        slot = s.LogoAlign switch
                        {
                            LogoAlign.Center => slot.AlignCenter(),
                            LogoAlign.End => rtl ? slot.AlignLeft() : slot.AlignRight(),
                            _ => rtl ? slot.AlignRight() : slot.AlignLeft(),
                        };
                        slot.Image(logo).FitHeight();
                    }
                    col.Item().PaddingBottom(4);
                }
                else if (ownHeader && company.Length > 0)
                {
                    col.Item().AlignCenter().Text(company).FontSize(15).Bold();
                }
                if (ownHeader) col.Item().PaddingVertical(5).LineHorizontal(1.2f).LineColor(LineColor);
                col.Item().AlignCenter().Text(title).FontSize(13).Bold();
                col.Item().AlignCenter().Text(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).FontSize(8).FontColor(Colors.Grey.Darken1);
                col.Item().PaddingBottom(8);
            });

            page.Content().Table(t =>
            {
                t.ColumnsDefinition(c => { foreach (DataColumn _ in table.Columns) c.RelativeColumn(); });
                t.Header(h =>
                {
                    foreach (DataColumn col in table.Columns)
                        h.Cell().Background("#F2F2F2").Border(0.5f).BorderColor(LineColor).Padding(4)
                         .AlignCenter().Text(col.ColumnName).SemiBold();
                });
                for (var r = 0; r < table.Rows.Count; r++)
                {
                    var bg = r % 2 == 1 ? "#FAFAFA" : "#FFFFFF";
                    foreach (var value in table.Rows[r].ItemArray)
                        t.Cell().Background(bg).Border(0.5f).BorderColor(LineColor).Padding(4)
                         .AlignCenter().Text(value?.ToString() ?? "");
                }
            });

            page.Footer().Column(col =>
            {
                if (s.FooterText.Length > 0)
                    col.Item().AlignCenter().Text(s.FooterText).FontSize(7.5f).FontColor(Colors.Grey.Darken1);
                col.Item().AlignCenter().Text(x =>
                {
                    x.DefaultTextStyle(st => st.FontSize(8).FontColor(Colors.Grey.Darken1));
                    x.Span(Loc.T("L_Page") + " ");
                    x.CurrentPageNumber();
                    x.Span(" " + Loc.T("L_Of") + " ");
                    x.TotalPages();
                });
            });
        }));
    }

    /// <summary>Pages as PNG for the printer (200 dpi) or a preview.</summary>
    public static IReadOnlyList<byte[]> Images(DataTable table, string title, int dpi = 200) =>
        Build(table, title).GenerateImages(new QuestPDF.Infrastructure.ImageGenerationSettings { RasterDpi = dpi, ImageFormat = ImageFormat.Png }).ToList();
}
