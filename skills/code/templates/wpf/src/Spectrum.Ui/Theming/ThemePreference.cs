using System;
using System.IO;

namespace Spectrum.Ui.Theming
{
    /// <summary>الثيمان المدعومان. لا ثالث، ولا استنتاج من ثيم النظام (Dis [DS-0] #1).</summary>
    public enum AppTheme { Dark, Light }

    /// <summary>
    /// تفضيل الثيم المحفوظ — بنفس نمط <see cref="Lang.LanguageManager"/>: ملف نصّي واحد
    /// في مجلد إعدادات التطبيق المستضيف، والمكتبة محايدة فلا تفترض مساراً بنفسها.
    ///
    /// الثيم ليس كاللغة في نقطة واحدة حاسمة: اللغة تتبدّل حيّاً، والثيم لا. الألوان
    /// ‏StaticResource والأنماط المختومة تجمّد فرشاتها ([DS-10] #13)، فالاختيار يُقرأ
    /// مرّة واحدة في App.OnStartup ويسري عند التشغيل التالي ([DS-7] #0، code [UI-9b]).
    ///
    /// ولهذا تُفصل القيمتان: <see cref="Current"/> هو ما أقلع به هذا التشغيل فعلاً،
    /// و<see cref="Pending"/> هو المحفوظ على القرص. لو غيّرت <c>Select</c> قيمة
    /// <c>Current</c> لصار كل من يقرأها يظنّ أن النوافذ تبدّلت والفرش ما زالت كما هي —
    /// فشل صامت. و<see cref="RestartRequired"/> هو فرق القيمتين، وهو ما تقوله شاشة
    /// الإعدادات للمستخدم بصراحة.
    /// </summary>
    public static class ThemePreference
    {
        /// <summary>الثيم الافتراضي عند أول تشغيل: الداكن (Dis [DS-0] #1).</summary>
        public const AppTheme Default = AppTheme.Dark;

        private static string? _settingsDir;

        /// <summary>الثيم الذي أقلع به هذا التشغيل — المطبَّق فعلاً على النوافذ.</summary>
        public static AppTheme Current { get; private set; } = Default;

        /// <summary>الثيم المحفوظ على القرص: ما سيُقلع به التشغيل التالي.</summary>
        public static AppTheme Pending { get; private set; } = Default;

        /// <summary>
        /// true إن اختار المستخدم ثيماً غير الذي يعمل الآن. شاشة الإعدادات تعرض عندها
        /// «يسري بعد إعادة التشغيل»؛ هذا الحدّ هيكليّ لا تهاون ([LT-7] #1).
        /// </summary>
        public static bool RestartRequired => Pending != Current;

        /// <summary>
        /// يُستدعى مرّة واحدة من <c>App.OnStartup</c> قبل <see cref="LightTheme.Apply"/>
        /// وقبل أي نافذة.
        /// </summary>
        /// <param name="settingsDir">
        /// مجلد إعدادات التطبيق المستضيف (مثل <c>%LocalAppData%\NetworkManagerPro</c>)،
        /// نفس المجلد الذي يأخذه <see cref="Lang.LanguageManager.Initialize"/>.
        /// </param>
        public static AppTheme Initialize(string settingsDir)
        {
            _settingsDir = settingsDir;
            Current = Pending = LoadSaved();
            return Current;
        }

        /// <summary>
        /// يحفظ اختيار المستخدم. لا يغيّر <see cref="Current"/> — النوافذ المفتوحة تبقى
        /// على ثيمها، ويسري الاختيار عند التشغيل التالي.
        /// </summary>
        public static void Select(AppTheme theme)
        {
            Pending = theme;
            SaveChoice(theme);
        }

        // ── حفظ الاختيار ─────────────────────────────────────────────────
        private static string? ChoiceFile =>
            _settingsDir == null ? null : Path.Combine(_settingsDir, "theme.txt");

        /// <summary>
        /// اختيار المستخدم المحفوظ، وإلا <see cref="Default"/>.
        ///
        /// وجود الملف هو الإشارة إلى أن المستخدم اختار، لا محتواه — وهنا لا ينفع
        /// بديل عن الداكن: لا استنتاج من ثيم ويندوز بقرار الهوية.
        /// </summary>
        private static AppTheme LoadSaved()
        {
            try
            {
                var file = ChoiceFile;
                if (file != null && File.Exists(file))
                {
                    var saved = File.ReadAllText(file).Trim();
                    if (saved.Equals("light", StringComparison.OrdinalIgnoreCase)) return AppTheme.Light;
                    if (saved.Equals("dark", StringComparison.OrdinalIgnoreCase)) return AppTheme.Dark;
                }
            }
            catch { /* ملف تالف أو مجلد غير مقروء → الافتراضي */ }

            return Default;
        }

        private static void SaveChoice(AppTheme theme)
        {
            try
            {
                var file = ChoiceFile;
                if (file == null) return;
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                File.WriteAllText(file, theme == AppTheme.Light ? "light" : "dark");
            }
            catch { /* مجلد للقراءة فقط → الاختيار لا يُحفظ، والتطبيق يستمر */ }
        }
    }
}
