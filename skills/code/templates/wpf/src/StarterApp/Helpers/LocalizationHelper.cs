using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using StarterApp.Services;

namespace StarterApp.Helpers;

public static class LocalizationHelper
{
    /// <summary>First run follows Windows: Arabic on Arabic Windows, English otherwise.</summary>
    public static AppLanguage SystemDefault =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.Arabic : AppLanguage.English;

    /// <summary>Every language comparison goes through here, so «System» never reads as English.</summary>
    public static AppLanguage Resolve(AppLanguage language) => language == AppLanguage.System ? SystemDefault : language;

    /// <summary>
    /// Swaps the Lang dictionary. Direction is not set here: every window binds FlowDirection to
    /// {DynamicResource AppFlow} from the dictionary, so it flips with it; setting it in code
    /// would break that binding.
    /// </summary>
    public static void ApplyLanguage(AppLanguage language)
    {
        var merged = Application.Current.Resources.MergedDictionaries;
        var existing = merged.FirstOrDefault(r => r.Source?.ToString().Contains("/Lang/") == true);
        if (existing != null) merged.Remove(existing);
        var file = Resolve(language) == AppLanguage.English ? "en" : "ar";
        merged.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/Lang/{file}.xaml", UriKind.Absolute) });
    }
}
