using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Spectrum.Ui.Theming
{
    /// <summary>
    /// Spectrum 2 Light for the Spectrum identity (Dis DS-0 #1, light-theme.md).
    ///
    /// نفس الهوية بقيم ألوان أخرى: كل ارتفاع ونصف قطر وحشوة وحجم خطّ وقالب تحكّم يبقى كما هو،
    /// ولا يتغيّر إلا رمز اللون. ولهذا لا ملفّ قوالب ثانٍ ولا نسخة ثانية من Controls.xaml —
    /// القيم تُستبدل في مكانها عند الإقلاع، تماماً كما يفعل <see cref="HighContrast"/>.
    ///
    /// والأسطح لا تُترجَم بخطوة الرمادي بل بدور الارتفاع (LT-1): في الثيمين كلاهما السطحُ
    /// الأعلى أقرب إلى الأبيض. فالفاتح إطارٌ رمادي يحمل بطاقات بيضاء، لا إطارٌ أبيض يحمل
    /// بطاقات رمادية. والترجمة خطوةً بخطوة (gray-25 ← gray-25) تثبّت الإطار عند الأبيض فلا
    /// يبقى فوقه مكان، فتستوي الواجهة: ‏ΔL* 4.2 بين الإطار والبطاقة حيث للداكن 8.2.
    ///
    /// حدّ معلَن: النمط المختوم يجمّد فرشاته، فاختيار الثيم يُقرأ مرّة عند الإقلاع ويسري عند
    /// التشغيل التالي (LT-7 #1). ولا يُعرض مبدّل حيّ.
    /// </summary>
    public static class LightTheme
    {
        /// <summary>
        /// القيمة الفاتحة لكل رمز لون في Tokens.xaml، بترتيبه (LT-4).
        ///
        /// الاسم يغطي مفتاحَي <c>&lt;name&gt;Color</c> و<c>&lt;name&gt;Brush</c> معاً. ورمزٌ
        /// غائب عن هذا الجدول يبقى بقيمته الداكنة على نافذة فاتحة — وهو أرجح عطب في الثيمين
        /// (DS-7 #4)، فكل رمز جديد يحتاج ثلاثة مواضع: هنا، وفي Tokens.xaml، ودوراً في
        /// HighContrast.
        /// </summary>
        private static readonly (string Token, string Hex)[] Map =
        {
            // Surfaces — بدور الارتفاع لا بخطوة الرمادي [LT-1]
            ("BgBase", "#FFE9E9E9"),        // gray-100: أغمق سطح
            ("BgLayer1", "#FFF3F3F3"),      // gray-75
            ("BgLayer2", "#FFFFFFFF"),      // gray-25: البطاقات بيضاء
            ("BgField", "#FFFFFFFF"),       // gray-25: الحقل أبيض، وحدّه هو ما يفصله
            ("Hover", "#FFE1E1E1"),         // gray-200
            ("Pressed", "#FFDADADA"),       // gray-300
            ("DisabledBg", "#FFE9E9E9"),    // gray-100
            ("TooltipBg", "#FFDADADA"),     // gray-300
            ("RestFill", "#00000000"),      // شفّاف، كما في الداكن
            ("SwitchTrack", "#FFDADADA"),   // gray-300

            // Lines — رتبة واحدة نحو الحبر [LT-2]
            ("Divider", "#FFC6C6C6"),           // gray-400
            ("Border", "#FF8F8F8F"),            // gray-500
            ("FieldBorder", "#FF717171"),       // gray-600
            ("FieldBorderHover", "#FF505050"),  // gray-700

            // Text — خطوات الرمادي نفسها؛ تنقلب من تلقائها
            ("TextStrong", "#FF131313"),        // gray-900
            ("Text", "#FF292929"),              // gray-800
            ("TextSecondary", "#FF505050"),     // gray-700
            ("TextDisabled", "#FF717171"),      // gray-600 [LT-5]
            ("Placeholder", "#FF505050"),       // gray-700
            ("OnState", "#FF131313"),           // gray-900 على تعبئة حالة فاتحة
            ("OnStateNegative", "#FFB72818"),   // negative-1000 [LT-5]

            // Accent
            ("Accent", "#FF3B63FB"),
            ("AccentHover", "#FF274DEA"),
            ("AccentText", "#FF274DEA"),        // accent-1000 [LT-5]
            ("AccentTextHover", "#FF1F3FC7"),   // accent-1100
            ("FocusRing", "#FF4B75FF"),
            ("OnAccent", "#FFFFFFFF"),

            // Semantic
            ("Negative", "#FFD73220"),
            ("NegativeHover", "#FFB72818"),
            ("NegativeText", "#FFD73220"),
            ("Positive", "#FF05834E"),
            ("PositiveText", "#FF036E45"),      // positive-1000 [LT-5]
            ("Notice", "#FFFC7D00"),
            ("OnNotice", "#FF131313"),          // gray-900: الأبيض على Notice يفشل في الثيمين
            ("Informative", "#FF3B63FB"),

            // Tints — النسب نفسها؛ الرمز الأساس هو ما ينقلب
            ("Selection", "#1A3B63FB"),         // accent بنسبة 10٪
            ("SelectionHover", "#263B63FB"),    // accent بنسبة 15٪
            ("RowHover", "#12131313"),          // gray-900 بنسبة 7٪ — الأبيض بنسبة 7٪ لا يُرى هنا
            ("Overlay", "#66000000"),           // أسود بنسبة 40٪، كما في الداكن

            // Compatibility alias: تستعمله عروض Spectrum.Ui المشتركة (AboutWindow)
            ("Success", "#FF036E45"),
        };

        /// <summary>هل طُبّق الثيم الفاتح في هذه العملية.</summary>
        public static bool IsApplied { get; private set; }

        /// <summary>
        /// ألوان الفاتح رمزاً رمزاً — لمن يبدّل الثيم أثناء التشغيل فيبني القواميس من جديد
        /// ويحتاج القيم نفسها دون حارس «مرّة واحدة قبل أول نافذة».
        /// </summary>
        public static IReadOnlyList<(string Token, string Hex)> Palette => Map;

        /// <summary>أسماء الرموز التي يعيد هذا الصنف تعيينها — للتدقيق.</summary>
        public static IReadOnlyList<string> Tokens { get; } = Map.Select(m => m.Token).ToArray();

        /// <summary>
        /// يُستدعى في App.OnStartup بعد base.OnStartup وقبل إنشاء أول نافذة أو قراءة أي مورد
        /// من الثيم، وبعد <see cref="HighContrast.ApplyIfActive"/> ولا يُستدعى إن فاز ذاك:
        /// التباين العالي يعلو الثيمين (LT-7 #2).
        ///
        /// ويعيد true إن وُجد رمز واحد على الأقل فاستُبدل.
        /// </summary>
        public static bool Apply(Application app)
        {
            ArgumentNullException.ThrowIfNull(app);
            if (IsApplied) return true;

            if (app.Windows.Count > 0)
            {
                Trace.TraceWarning("LightTheme.Apply ran after a window was created; styles already sealed keep their dark brushes.");
            }

            var values = new Dictionary<object, object>();
            foreach ((string token, string hex) in Map)
            {
                var color = (Color)ColorConverter.ConvertFromString(hex);
                var brush = new SolidColorBrush(color);
                brush.Freeze();
                values[token + "Color"] = color;
                values[token + "Brush"] = brush;
            }

            int replaced = 0;
            foreach (ResourceDictionary dictionary in Walk(app.Resources).ToList())
            {
                // استبدال قيمة لا نمط: المرور على MergedDictionaries يزور القاموس نفسه أكثر من
                // مرّة (AppTheme يدمج Controls الذي يدمج Tokens بنفسه)، وتكرار استبدال القيمة
                // لا يضرّ — بخلاف استبدال نمط، فهو يراكم BasedOn على نتيجة المرور السابق.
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
                Trace.TraceWarning("LightTheme.Apply found no Spectrum token; is Themes/Spectrum/AppTheme.xaml merged into Application.Resources?");
                return false;
            }

            IsApplied = true;
            return true;
        }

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
