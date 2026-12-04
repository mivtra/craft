using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace StarterApp.Helpers;

/// <summary>
/// يحوّل أي DataGrid معروض إلى جدول بيانات للتصدير — بنفس الأعمدة والتنسيق الذي يراه
/// المستخدم (بما فيها محوّلات العملة/الحالة). يتجاهل أعمدة الإجراءات (أزرار).
///
/// نقرأ القيم عبر مسار الربط بالانعكاس لا عبر خلايا الجدول، لأن الجدول يُحقّق الصفوف
/// المرئية فقط (virtualization) فتخرج الصفوف المخفية فارغة لو اعتمدنا على الخلايا.
/// </summary>
public static class GridExport
{
    /// <summary>يبحث عن أول DataGrid داخل شجرة العناصر.</summary>
    public static DataGrid? FindGrid(DependencyObject? root)
    {
        if (root == null) return null;
        if (root is DataGrid g && g.IsVisible) return g;
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
        {
            var found = FindGrid(VisualTreeHelper.GetChild(root, i));
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>يبني جدول بيانات من أعمدة الجدول وعناصره.</summary>
    public static DataTable ToDataTable(DataGrid grid)
    {
        // جدول التقارير مصدره DataView بأعمدة مولّدة: يُصدَّر جدوله نفسه بأنواعه (أرقام وتواريخ)
        // — قراءة الخلايا بالانعكاس على DataRowView كانت تُرجع فراغاً فتخرج الخلايا فارغة.
        if (grid.ItemsSource is DataView view) return view.ToTable();

        var table = new DataTable();
        var getters = new List<Func<object, string>>();

        foreach (var col in grid.Columns)
        {
            // A template column exports its SortMemberPath value (an enum through its E_ text), so an
            // icon + label cell keeps its label in Excel/PDF; one without it (row actions) is skipped.
            if (col is DataGridTemplateColumn { SortMemberPath: { Length: > 0 } member } && col.Header?.ToString() is { Length: > 0 } th)
            {
                table.Columns.Add(UniqueName(table, th));
                var enumText = new Converters.EnumTextConverter();
                getters.Add(item => ResolvePath(item, member) is { } v
                    ? (v is Enum ? enumText.Convert(v, typeof(string), null!, CultureInfo.CurrentCulture)?.ToString() ?? "" : v.ToString() ?? "")
                    : "");
                continue;
            }
            if (col is not DataGridTextColumn text || text.Binding is not Binding binding) continue;

            var header = col.Header?.ToString();
            if (string.IsNullOrWhiteSpace(header)) continue;

            var path = binding.Path?.Path ?? string.Empty;
            var converter = binding.Converter;
            var parameter = binding.ConverterParameter;
            var format = binding.StringFormat;

            table.Columns.Add(UniqueName(table, header));
            getters.Add(item =>
            {
                object? value = ResolvePath(item, path);
                if (converter != null)
                    value = converter.Convert(value!, typeof(string), parameter!, CultureInfo.CurrentCulture);
                else if (!string.IsNullOrEmpty(format) && value != null)
                    return string.Format(CultureInfo.CurrentCulture, format.Contains('{') ? format : "{0:" + format + "}", value);
                return value?.ToString() ?? string.Empty;
            });
        }

        if (grid.ItemsSource is IEnumerable items)
        {
            foreach (var item in items)
            {
                if (item == null) continue;
                var row = table.NewRow();
                for (int c = 0; c < getters.Count; c++)
                {
                    try { row[c] = getters[c](item); }
                    catch { row[c] = string.Empty; }
                }
                table.Rows.Add(row);
            }
        }

        return table;
    }

    /// <summary>يقرأ قيمة عبر مسار خصائص متداخل (مثل Customer.Name) بأمان.</summary>
    private static object? ResolvePath(object? item, string path)
    {
        if (item == null || string.IsNullOrEmpty(path)) return item;
        object? current = item;
        foreach (var part in path.Split('.'))
        {
            if (current == null) return null;
            PropertyInfo? pi = current.GetType().GetProperty(part);
            if (pi == null) return null;
            current = pi.GetValue(current);
        }
        return current;
    }

    private static string UniqueName(DataTable table, string name)
    {
        var candidate = name;
        int i = 2;
        while (table.Columns.Contains(candidate)) candidate = $"{name} ({i++})";
        return candidate;
    }
}
