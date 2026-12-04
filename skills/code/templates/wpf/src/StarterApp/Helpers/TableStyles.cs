using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;

namespace StarterApp.Helpers;

/// <summary>
/// تخطيط كل جدول في البرنامج من مكان واحد — بلا لمس 30 شاشة :
/// <list type="bullet">
/// <item>رأس كل عمود موسّط.</item>
/// <item>النصّ الخالص بمحاذاة بداية اللغة (يمين بالعربية، يسار بالإنجليزية)، والأرقام والمبالغ
///       والتواريخ والرموز موسّطة. بلا التفاف داخل الخلية.</item>
/// <item>عرض الأعمدة يُحسب من المحتوى الفعلي (الرأس وكل الخلايا، بخطّ الجدول نفسه) لا بالتساوي:
///       كل عمود يأخذ ما يكفي محتواه، والفائض يُوزَّع على أعمدة النصّ بنسبة محتواها. إن لم يكفِ
///       عرض الجدول كلّ المحتوى ظهر شريط تمرير أفقي بدل قصّ النصّ.</item>
/// </list>
/// يُعاد القياس عند تغيّر البيانات أو الأعمدة، ويُعاد التوزيع وحده عند تغيّر العرض — كلاهما
/// مؤجَّل إلى ما بعد آخر تغيير (أولوية Loaded) فيقع مرّة لا مع كل صفّ.
/// </summary>
public static class TableStyles
{
    /// <summary>عدد الصفوف التي تُقاس: يكفي القوائم الفعلية دون كلفة على الكبيرة جدّاً.</summary>
    private const int SampleRows = 600;
    private const double Safety = 2;

    private static bool _registered;

    private static readonly DependencyProperty StateProperty =
        DependencyProperty.RegisterAttached("TableLayoutState", typeof(State), typeof(TableStyles));

    private sealed class State
    {
        public bool Pending;
        public bool Remeasure = true;
        public double[]? Required;
        public bool[]? Flexible;
        public DataGridColumn[]? Columns;
    }

    public static void Register()
    {
        if (_registered) return;
        _registered = true;
        // Loaded لا يصل إلى معالج الصنف: ويندوز يرسله فقط لعنصر له معالج خاص به (لهذا لم يتوسّط
        // الرأس قبل 2.2 إلا في جدول لوحة التحكم). SizeChanged يقع لكل جدول عند أول رسم.
        EventManager.RegisterClassHandler(typeof(DataGrid), FrameworkElement.SizeChangedEvent,
            new SizeChangedEventHandler((sender, _) => { if (sender is DataGrid grid && grid.GetValue(StateProperty) is null) Attach(grid); }));
        EventManager.RegisterClassHandler(typeof(DataGrid), FrameworkElement.LoadedEvent,
            new RoutedEventHandler((sender, _) => { if (sender is DataGrid grid) Attach(grid); }));
    }

    private static void Attach(DataGrid grid)
    {
        if (grid.GetValue(StateProperty) is State existing)
        {
            existing.Remeasure = true;
            Schedule(grid);
            return;
        }
        grid.SetValue(StateProperty, new State());
        grid.SizeChanged += (_, e) => { if (e.WidthChanged) Schedule(grid); };
        ((INotifyCollectionChanged)grid.Items).CollectionChanged += (_, _) => Remeasure(grid);
        grid.Columns.CollectionChanged += (_, _) => Remeasure(grid);
        grid.IsVisibleChanged += (_, _) => { if (grid.IsVisible) Remeasure(grid); };
        Schedule(grid);
    }

    private static void Remeasure(DataGrid grid)
    {
        if (grid.GetValue(StateProperty) is State s) s.Remeasure = true;
        Schedule(grid);
    }

    private static void Schedule(DataGrid grid)
    {
        if (grid.GetValue(StateProperty) is not State s || s.Pending) return;
        s.Pending = true;
        grid.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            s.Pending = false;
            try { Apply(grid, s); }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
            {
                Services.AppLog.Error("TableLayout", ex);
            }
        });
    }

    private static void Apply(DataGrid grid, State s)
    {
        if (!grid.IsVisible || grid.ActualWidth < 40 || grid.Columns.Count == 0) return;

        if (Application.Current?.TryFindResource("TableHeaderCentered") is Style centered)
        {
            if (!ReferenceEquals(grid.ColumnHeaderStyle, centered)) grid.ColumnHeaderStyle = centered;
            foreach (var c in grid.Columns) if (c.HeaderStyle is null) c.HeaderStyle = centered;
        }

        var columns = grid.Columns.Where(c => c.Visibility == Visibility.Visible).ToArray();
        if (s.Remeasure || s.Columns is null || !s.Columns.SequenceEqual(columns))
        {
            Measure(grid, columns, out var required, out var flexible);
            s.Required = required;
            s.Flexible = flexible;
            s.Columns = columns;
            s.Remeasure = false;
        }
        Distribute(grid, s.Columns!, s.Required!, s.Flexible!);
    }

    // ── القياس ────────────────────────────────────────────────────────

    private static void Measure(DataGrid grid, DataGridColumn[] columns, out double[] required, out bool[] flexible)
    {
        var font = Application.Current.TryFindResource("AppFont") as FontFamily ?? grid.FontFamily;
        var cellSize = Application.Current.TryFindResource("FontSizeTable") is double cs ? cs : grid.FontSize;
        var headSize = Application.Current.TryFindResource("FontSizeSmall") is double hs ? hs : grid.FontSize;
        var pad = grid.CellStyle is { } current && current.Setters.OfType<Setter>().Any(x => x.Property == Control.PaddingProperty && x.Value is Thickness t && t.Left == CompactPad) ? CompactPad * 2
            : Application.Current.TryFindResource("FieldPadding") is Thickness p ? p.Left + p.Right : 24;
        var items = grid.Items.Cast<object>().Where(i => i is not null && i != CollectionView.NewItemPlaceholder)
                        .Take(SampleRows).ToList();
        var itemType = ItemType(grid);

        required = new double[columns.Length];
        flexible = new bool[columns.Length];
        for (var i = 0; i < columns.Length; i++)
        {
            var column = columns[i];
            var head = TextWidth(column.Header as string ?? column.Header?.ToString() ?? "", font, headSize, FontWeights.SemiBold) + pad + Safety;

            switch (column)
            {
                case DataGridTextColumn text when text.Binding is Binding binding:
                    var numeric = IsNumeric(text, binding, itemType, items);
                    Align(text, numeric);
                    var widest = 0d;
                    foreach (var item in items) widest = Math.Max(widest, CellWidth(text, binding, item, font, cellSize));
                    required[i] = Math.Max(head, widest + pad + Safety);
                    flexible[i] = !numeric;
                    break;

                case DataGridCheckBoxColumn:
                    required[i] = Math.Max(head, 48);
                    break;

                case DataGridTemplateColumn template:
                    var design = Design(template);
                    IEnumerable<object?> sample = items.Count > 0 ? items.Take(80).Cast<object?>() : new object?[] { null };
                    // الصفوف المرسومة أوّلاً: ربط القالب فيها مكتمل (الشارة بنصّها). القالب المحمَّل خارج
                    // الشجرة يؤجّل ربطه فيُقاس فارغاً — يُستعمل فقط قبل أن يُرسم أي صفّ.
                    var content = RealizedWidth(grid, template);
                    if (content <= 0)
                        foreach (var item in sample) content = Math.Max(content, TemplateWidth(template, item, font, cellSize));
                    var input = HasInput(template);
                    // حقل إدخال: لا يقلّ عن عرضه المصمَّم ولا عن الحقل نفسه (كان كمبوبوكس الأيام يُقصّ).
                    required[i] = input && design.IsAbsolute
                        ? Math.Max(head, Math.Max(design.Value, content + pad + Safety))
                        : Math.Max(Math.Max(head, content + pad + Safety), template.MinWidth);
                    if (!input && design.IsAbsolute && content <= 0) required[i] = Math.Max(head, design.Value);
                    // عمود نجمة في الشاشة (الملاحظات، اسم الصنف في المحرّر) يأخذ من الفائض.
                    flexible[i] = design.IsStar;
                    if (flexible[i]) required[i] = Math.Max(required[i], 140);
                    break;

                default:
                    required[i] = Math.Max(head, column.ActualWidth);
                    break;
            }
        }
        // لا عمود نصّ في الجدول: الفائض على الكل بنسبة محتواه.
        if (!flexible.Any(f => f)) Array.Fill(flexible, true);
    }

    private const double CompactPad = 6;
    private static Style? _compactCell;
    private static Style? _compactBasis;

    /// <summary>
    /// خلية بحشوة 6 بدل 12 — تُستعمل فقط حين لا يتّسع المحتوى بالحشوة العادية. تُبنى من جديد مع
    /// كل ثيم: النمط يحمل لون النصّ، ونسخة الثيم الداكن على الفاتح تُخرج نصّاً باهتاً.
    /// </summary>
    private static Style? CompactCell
    {
        get
        {
            if (Application.Current?.TryFindResource("TableCell") is not Style basis) return null;
            if (!ReferenceEquals(basis, _compactBasis))
            {
                _compactBasis = basis;
                _compactCell = new Style(typeof(DataGridCell), basis) { Setters = { new Setter(Control.PaddingProperty, new Thickness(CompactPad, 0, CompactPad, 0)) } };
            }
            return _compactCell;
        }
    }

    private static void Distribute(DataGrid grid, DataGridColumn[] columns, double[] required, bool[] flexible)
    {
        var available = Available(grid);
        var total = required.Sum();
        // لا يتّسع: تُضيَّق حشوة الخلايا أولاً (قبل أي تمرير أفقي)، ثم يُعاد القياس.
        if (total > available + 1 && CompactCell is { } compact && !ReferenceEquals(grid.CellStyle, compact)
            && (grid.CellStyle is null || ReferenceEquals(grid.CellStyle, Application.Current.TryFindResource("TableCell"))))
        {
            grid.CellStyle = compact;
            Remeasure(grid);
            return;
        }
        var extra = Math.Max(0, available - total);
        var flexTotal = required.Where((_, i) => flexible[i]).Sum();

        for (var i = 0; i < columns.Length; i++)
        {
            var width = required[i] + (flexible[i] && flexTotal > 0 ? extra * required[i] / flexTotal : 0);
            width = Math.Floor(width);
            columns[i].MinWidth = 0;
            if (!columns[i].Width.IsAbsolute || Math.Abs(columns[i].Width.Value - width) > 0.5)
                columns[i].Width = new DataGridLength(width);
        }
        // ما لا يتّسع يُمرَّر أفقياً ولا يُقصّ.
        ScrollViewer.SetHorizontalScrollBarVisibility(grid, total > available + 1 ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
    }

    private static double Available(DataGrid grid)
    {
        var width = grid.ActualWidth - grid.BorderThickness.Left - grid.BorderThickness.Right - grid.Padding.Left - grid.Padding.Right;
        if (FindChild<ScrollViewer>(grid) is { } sv)
        {
            if (sv.ComputedVerticalScrollBarVisibility == Visibility.Visible)
                width -= SystemParameters.VerticalScrollBarWidth + 12; // الشريط وحشوته (AppTable)
        }
        return Math.Max(0, width - 2);
    }

    // ── المحاذاة ──────────────────────────────────────────────────────

    /// <summary>عرض العمود كما صُمّم في الشاشة — يُحفظ قبل أن يكتب التخطيط عرضه فوقه.</summary>
    private static readonly DependencyProperty DesignWidthProperty =
        DependencyProperty.RegisterAttached("TableLayoutDesignWidth", typeof(DataGridLength?), typeof(TableStyles));

    private static DataGridLength Design(DataGridColumn column)
    {
        if (column.GetValue(DesignWidthProperty) is DataGridLength known) return known;
        column.SetValue(DesignWidthProperty, column.Width);
        return column.Width;
    }

    private static readonly DependencyProperty AlignedProperty =
        DependencyProperty.RegisterAttached("TableLayoutAligned", typeof(bool), typeof(TableStyles));

    /// <summary>النصّ ببداية اللغة، والرقم موسّط؛ بلا التفاف. نمط الشاشة الأصلي أساسٌ للجديد.</summary>
    private static void Align(DataGridTextColumn column, bool numeric)
    {
        if ((bool)column.GetValue(AlignedProperty)) return;
        column.SetValue(AlignedProperty, true);
        var style = new Style(typeof(TextBlock), column.ElementStyle ?? Application.Current.TryFindResource("CellText") as Style);
        style.Setters.Add(new Setter(FrameworkElement.HorizontalAlignmentProperty, numeric ? HorizontalAlignment.Center : HorizontalAlignment.Left));
        style.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, numeric ? TextAlignment.Center : TextAlignment.Left));
        style.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.NoWrap));
        // حشوة الخلية تكفي؛ هامش النصّ فوقها كان يأكل 12 نقطة من كل عمود.
        style.Setters.Add(new Setter(FrameworkElement.MarginProperty, new Thickness(0)));
        column.ElementStyle = style;
    }

    private static readonly HashSet<Type> NumericTypes =
    [
        typeof(decimal), typeof(double), typeof(float), typeof(int), typeof(long), typeof(short),
        typeof(DateTime), typeof(DateOnly), typeof(TimeSpan),
    ];

    /// <summary>
    /// رقم = محوّل مبلغ/كمية/عملة/تاريخ، أو تنسيق رقمي، أو خاصية رقمية/تاريخ، أو عمود رموز لاتينية
    /// (الكود والهاتف: نمط LTR) — كلها توسَّط كالأرقام.
    /// </summary>
    private static bool IsNumeric(DataGridTextColumn column, Binding binding, Type? itemType, List<object> items)
    {
        if (binding.Converter is Converters.DateConverter or Converters.MoneyConverter) return true;
        if (!string.IsNullOrEmpty(binding.StringFormat)) return true;
        if (column.ElementStyle is { } es && ReferenceEquals(es, Application.Current.TryFindResource("TableTextWrapLtr"))) return true;
        var path = binding.Path?.Path;
        if (string.IsNullOrEmpty(path)) return false;
        var type = itemType is null ? null : PropertyType(itemType, path);
        if (type is null && items.FirstOrDefault(i => i is not System.Data.DataRowView) is { } sample) type = PropertyType(sample.GetType(), path);
        if (type is null && items.FirstOrDefault() is System.Data.DataRowView row && row.Row.Table.Columns.Contains(path.Trim('[', ']')))
            type = row.Row.Table.Columns[path.Trim('[', ']')]!.DataType;
        return type is not null && NumericTypes.Contains(Nullable.GetUnderlyingType(type) ?? type);
    }

    private static Type? PropertyType(Type type, string path)
    {
        foreach (var part in path.Split('.'))
        {
            var pi = type.GetProperty(part, BindingFlags.Public | BindingFlags.Instance);
            if (pi is null) return null;
            type = pi.PropertyType;
        }
        return type;
    }

    private static Type? ItemType(DataGrid grid)
    {
        var source = grid.ItemsSource is ICollectionView view ? view.SourceCollection : grid.ItemsSource;
        return source?.GetType().GetInterfaces()
            .FirstOrDefault(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            ?.GetGenericArguments()[0];
    }

    // ── قياس النصّ ────────────────────────────────────────────────────

    private static double TextWidth(string text, FontFamily font, double size, FontWeight weight)
    {
        if (text.Length == 0) return 0;
        var tb = new TextBlock { Text = text, FontFamily = font, FontSize = size, FontWeight = weight };
        tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return tb.DesiredSize.Width;
    }

    private static double CellWidth(DataGridTextColumn column, Binding binding, object item, FontFamily font, double size)
    {
        var tb = new TextBlock { FontFamily = font, FontSize = size, DataContext = item };
        if (column.ElementStyle is { } style) tb.Style = style;
        tb.SetBinding(TextBlock.TextProperty, binding);
        tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return tb.DesiredSize.Width;
    }

    private static double RealizedWidth(DataGrid grid, DataGridColumn column)
    {
        var widest = 0d;
        foreach (var item in grid.Items)
        {
            if (grid.ItemContainerGenerator.ContainerFromItem(item) is not DataGridRow row) continue;
            if (column.GetCellContent(row) is not FrameworkElement cell) continue;
            var target = cell is ContentPresenter cp && VisualTreeHelper.GetChildrenCount(cp) > 0
                ? VisualTreeHelper.GetChild(cp, 0) as UIElement ?? cell : cell;
            target.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            widest = Math.Max(widest, target.DesiredSize.Width);
        }
        return widest;
    }

    private static double TemplateWidth(DataGridTemplateColumn column, object? item, FontFamily font, double size)
    {
        if (column.CellTemplate?.LoadContent() is not UIElement content) return 0;
        var host = new Border { Child = content, DataContext = item };
        TextElement.SetFontFamily(host, font);
        TextElement.SetFontSize(host, size);
        host.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return host.DesiredSize.Width;
    }

    /// <summary>هل في قالب الخلية حقل يكتب فيه المستخدم؟</summary>
    private static bool HasInput(DataGridTemplateColumn column)
    {
        var root = (column.CellEditingTemplate ?? column.CellTemplate)?.LoadContent();
        return root is not null && Descendants(root).Any(d => d is TextBox or ComboBox or DatePicker);
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        yield return root;
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
            foreach (var d in Descendants(child)) yield return d;
    }

    private static T? FindChild<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T found) return found;
            if (FindChild<T>(child) is { } deeper) return deeper;
        }
        return null;
    }
}
