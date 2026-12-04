using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Spectrum.Ui.Theming
{
    /// <summary>The Windows system colour a Spectrum colour token takes in High Contrast.</summary>
    public enum ContrastRole
    {
        /// <summary><see cref="SystemColors.WindowColor"/>: every surface.</summary>
        Window,

        /// <summary><see cref="SystemColors.WindowTextColor"/>: text, glyphs, field and popover borders.</summary>
        WindowText,

        /// <summary><see cref="SystemColors.HighlightColor"/>: hover, pressed, checked, selected and accent fills, focus ring.</summary>
        Highlight,

        /// <summary><see cref="SystemColors.HighlightTextColor"/>: content on a Highlight fill.</summary>
        HighlightText,

        /// <summary><see cref="SystemColors.GrayTextColor"/>: disabled content, placeholders, dividers.</summary>
        GrayText,

        /// <summary><see cref="SystemColors.HotTrackColor"/>: links.</summary>
        HotTrack,

        /// <summary>Fully transparent: tints that carry no meaning in High Contrast.</summary>
        Transparent,
    }

    /// <summary>
    /// Windows High Contrast for the Spectrum identity (design DS-7, code UI-9).
    ///
    /// يعيد تعيين كل رمز لون في Themes/Spectrum/Tokens.xaml إلى لون نظام من ثيم التباين
    /// العالي، مرة واحدة عند الإقلاع وقبل أن ينشئ أي نمط فرشاته. الأنماط تقرأ الرموز بـ
    /// StaticResource داخل Controls.xaml، فلا يصلها قاموس يُدمج فوقها في التطبيق؛ لذلك
    /// يُستبدل الرمز في كل قاموس يملكه.
    ///
    /// حدّ معلَن: النمط المختوم يجمّد فرشاته، فتبديل التباين العالي أثناء التشغيل لا يغيّر
    /// النوافذ المفتوحة؛ يسري عند التشغيل التالي.
    /// </summary>
    public static class HighContrast
    {
        // Every colour token of Tokens.xaml. Each name covers its <name>Color and <name>Brush
        // keys. A token missing here keeps its dark value in High Contrast: map every new token.
        private static readonly (string Token, ContrastRole Role)[] Map =
        {
            // Surfaces
            ("BgBase", ContrastRole.Window),
            ("BgLayer1", ContrastRole.Window),
            ("BgLayer2", ContrastRole.Window),
            ("BgField", ContrastRole.Window),
            ("Hover", ContrastRole.Highlight),
            ("Pressed", ContrastRole.Highlight),
            ("DisabledBg", ContrastRole.Window),
            ("TooltipBg", ContrastRole.Highlight),
            ("RestFill", ContrastRole.Window),
            ("SwitchTrack", ContrastRole.Window),

            // Lines
            ("Divider", ContrastRole.GrayText),
            ("Border", ContrastRole.WindowText),
            ("FieldBorder", ContrastRole.WindowText),
            ("FieldBorderHover", ContrastRole.Highlight),

            // Text
            ("TextStrong", ContrastRole.WindowText),
            ("Text", ContrastRole.WindowText),
            ("TextSecondary", ContrastRole.WindowText),
            ("TextDisabled", ContrastRole.GrayText),
            ("Placeholder", ContrastRole.GrayText),
            ("OnState", ContrastRole.HighlightText),
            ("OnStateNegative", ContrastRole.HighlightText),

            // Accent
            ("Accent", ContrastRole.Highlight),
            ("AccentHover", ContrastRole.Highlight),
            ("AccentText", ContrastRole.HotTrack),
            ("AccentTextHover", ContrastRole.HotTrack),
            ("FocusRing", ContrastRole.Highlight),
            ("OnAccent", ContrastRole.HighlightText),

            // Semantic: meaning is carried by glyph and text, never by hue alone.
            ("Negative", ContrastRole.Highlight),
            ("NegativeHover", ContrastRole.Highlight),
            ("NegativeText", ContrastRole.WindowText),
            ("Positive", ContrastRole.Highlight),
            ("PositiveText", ContrastRole.WindowText),
            ("Notice", ContrastRole.Highlight),
            ("OnNotice", ContrastRole.HighlightText),
            ("Informative", ContrastRole.Highlight),

            // Tints
            ("Selection", ContrastRole.Highlight),
            ("SelectionHover", ContrastRole.Highlight),
            ("RowHover", ContrastRole.Transparent),
            ("Overlay", ContrastRole.Transparent),

            // Compatibility alias (brush only)
            ("Success", ContrastRole.WindowText),
        };

        /// <summary>True once the tokens have been remapped in this process.</summary>
        public static bool IsApplied { get; private set; }

        /// <summary>The token names this class remaps, for audits.</summary>
        public static IReadOnlyList<string> Tokens { get; } = Map.Select(m => m.Token).ToArray();

        /// <summary>
        /// يُستدعى في App.OnStartup بعد base.OnStartup وقبل إنشاء أول نافذة أو قراءة أي مورد من الثيم.
        /// يعيد true إن كان التباين العالي مفعّلاً وطُبّق.
        /// </summary>
        public static bool ApplyIfActive(Application app)
        {
            ArgumentNullException.ThrowIfNull(app);
            return SystemParameters.HighContrast && Apply(app, SystemPalette);
        }

        /// <summary>
        /// Remaps every colour token through <paramref name="palette"/>. <see cref="ApplyIfActive"/>
        /// passes <see cref="SystemPalette"/>; a test harness may pass fixed colours to render
        /// High Contrast without changing the system settings. Returns true if any token was remapped.
        /// </summary>
        public static bool Apply(Application app, Func<ContrastRole, Color> palette)
        {
            ArgumentNullException.ThrowIfNull(app);
            ArgumentNullException.ThrowIfNull(palette);
            if (IsApplied) return true;

            if (app.Windows.Count > 0)
            {
                Trace.TraceWarning("HighContrast.Apply ran after a window was created; styles already sealed keep their dark brushes.");
            }

            var values = new Dictionary<object, object>();
            foreach ((string token, ContrastRole role) in Map)
            {
                Color color = palette(role);
                var brush = new SolidColorBrush(color);
                brush.Freeze();
                values[token + "Color"] = color;
                values[token + "Brush"] = brush;
            }

            int replaced = 0;
            foreach (ResourceDictionary dictionary in Walk(app.Resources).ToList())
            {
                // Own keys only. Writing a key into a dictionary that merely merges Tokens.xaml
                // would shadow nothing the styles see: they resolve inside Controls.xaml.
                foreach (object key in dictionary.Keys.Cast<object>().ToList())
                {
                    if (values.TryGetValue(key, out object? value))
                    {
                        dictionary[key] = value;
                        replaced++;
                    }
                }
            }

            if (replaced == 0)
            {
                Trace.TraceWarning("HighContrast.Apply found no Spectrum token; is Themes/Spectrum/AppTheme.xaml merged into Application.Resources?");
                return false;
            }

            IsApplied = true;
            return true;
        }

        /// <summary>The live Windows colours of the active High Contrast theme.</summary>
        public static Color SystemPalette(ContrastRole role) => role switch
        {
            ContrastRole.Window => SystemColors.WindowColor,
            ContrastRole.WindowText => SystemColors.WindowTextColor,
            ContrastRole.Highlight => SystemColors.HighlightColor,
            ContrastRole.HighlightText => SystemColors.HighlightTextColor,
            ContrastRole.GrayText => SystemColors.GrayTextColor,
            ContrastRole.HotTrack => SystemColors.HotTrackColor,
            ContrastRole.Transparent => Colors.Transparent,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
        };

        private static IEnumerable<ResourceDictionary> Walk(ResourceDictionary root)
        {
            yield return root;
            foreach (ResourceDictionary merged in root.MergedDictionaries)
            {
                foreach (ResourceDictionary inner in Walk(merged))
                {
                    yield return inner;
                }
            }
        }
    }
}
