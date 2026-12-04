using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Spectrum.Ui.Theming
{
    /// <summary>
    /// يُبقي إطار ويندوز الأصلي ويطليه داكناً ليطابق BgLayer1 في هوية Spectrum (Dis DS-7).
    ///
    /// النافذة الرئيسية تحتفظ بإطار النظام (السحب، Aero Snap، أزرار التحكم) — لا إطار مخصص.
    /// الخاصية 20 تعمل على ويندوز 10 20H1 فما بعد وويندوز 11، والخاصيتان 35 و36 على
    /// ويندوز 11 وحده؛ على ما قبله يرفضهما النظام بصمت ويبقى الإطار الداكن الافتراضي.
    /// </summary>
    public static class DarkCaption
    {
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;

        // COLORREF is 0x00BBGGRR, NOT 0x00RRGGBB. The defaults below are neutral grays,
        // so their byte order is moot - a tinted caption set by a host is not, and a
        // channel-swapped one looks like a different colour, not like a bug.
        private const int DefaultCaptionColor = 0x001B1B1B; // BgLayer1
        private const int TextColor = 0x00DBDBDB;           // Text

        /// <summary>
        /// لون شريط العنوان بصيغة COLORREF (‏0x00BBGGRR). يضبطه المنتج المضيف قبل
        /// <see cref="Register"/> إن أراد شريطاً بلون هويّته، وإلا بقي BgLayer1.
        ///
        /// خاصيةٌ لا ثابت: المكتبة مشتركة بين منتجات، ولون أحدها ليس لون غيره.
        /// </summary>
        public static int CaptionColor { get; set; } = DefaultCaptionColor;

        /// <summary>يحوّل ‎#RRGGBB إلى COLORREF — يستر انقلاب البايتات عن المستدعي.</summary>
        public static int ColorRef(byte r, byte g, byte b) => (b << 16) | (g << 8) | r;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private static bool _registered;

        /// <summary>يُستدعى مرة واحدة في App.OnStartup قبل إنشاء أول نافذة.</summary>
        public static void Register()
        {
            if (_registered) return;
            _registered = true;
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
                new RoutedEventHandler((sender, _) => Apply((Window)sender)));
        }

        /// <summary>يطبّق الإطار الداكن على نافذة بعينها (للنوافذ المنشأة قبل Register).</summary>
        public static void Apply(Window window)
        {
            // High Contrast: the caption belongs to the contrast theme; never paint over it.
            if (SystemParameters.HighContrast || HighContrast.IsApplied) return;

            // شارة داكنة فوق نافذة فاتحة عطبٌ لا أسلوب ([DS-7] #1، [LT-7] #3). المستضيف
            // يُفترض ألا يستدعي Register تحت الفاتح أصلاً، وهذا الحرس يمنع الضرر إن نسي.
            if (LightTheme.IsApplied) return;

            IntPtr hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd == IntPtr.Zero) return;

            int on = 1;
            int caption = CaptionColor;
            int text = TextColor;
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref on, sizeof(int));
            DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref caption, sizeof(int));
            DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref text, sizeof(int));
        }
    }
}
