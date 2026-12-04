using System;
using System.Windows.Media;

namespace Spectrum.Ui.Theming
{
    /// <summary>
    /// ألوان تقارب ثيمَي التباين العالي الأسود والأبيض في ويندوز.
    ///
    /// لعرض الوضع وقياسه دون تغيير إعدادات الجهاز: فحصٌ يتطلّب تبديل إعداد نظام
    /// لا يُجرى، ولهذا لم يكن التباين العالي يُراجَع إلا بالكلام.
    ///
    /// ومكانها هنا لا في مِجَسّ العرض وحده: المنتجات تحتاجها لتصيّر نوافذها
    /// الحقيقية بها (<c>--hc-black</c> و<c>--hc-white</c>)، ونسختان من اللوحة
    /// تتفرّقان بصمت فيصير فحص المنتج يقيس ألواناً غير التي قاسها المِجَسّ.
    ///
    /// والوسيط <c>--hc</c> وحده يستعمل ألوان النظام الحيّة بدلاً منها
    /// (<see cref="HighContrast.SystemPalette"/>).
    /// </summary>
    public static class ContrastPalettes
    {
        public static Color Black(ContrastRole role) => role switch
        {
            ContrastRole.Window => Color.FromRgb(0x00, 0x00, 0x00),
            ContrastRole.WindowText => Color.FromRgb(0xFF, 0xFF, 0xFF),
            ContrastRole.Highlight => Color.FromRgb(0x1A, 0xEB, 0xFF),
            ContrastRole.HighlightText => Color.FromRgb(0x00, 0x00, 0x00),
            ContrastRole.GrayText => Color.FromRgb(0x3F, 0xF2, 0x3F),
            ContrastRole.HotTrack => Color.FromRgb(0xFF, 0xFF, 0x00),
            ContrastRole.Transparent => Colors.Transparent,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
        };

        public static Color White(ContrastRole role) => role switch
        {
            ContrastRole.Window => Color.FromRgb(0xFF, 0xFF, 0xFF),
            ContrastRole.WindowText => Color.FromRgb(0x00, 0x00, 0x00),
            ContrastRole.Highlight => Color.FromRgb(0x37, 0x00, 0x6E),
            ContrastRole.HighlightText => Color.FromRgb(0xFF, 0xFF, 0xFF),
            ContrastRole.GrayText => Color.FromRgb(0x60, 0x00, 0x00),
            ContrastRole.HotTrack => Color.FromRgb(0x00, 0x00, 0x9F),
            ContrastRole.Transparent => Colors.Transparent,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
        };
    }
}
