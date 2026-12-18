using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using StarterApp.Helpers;
using StarterApp.Services;

namespace StarterApp.Views.Pages;

public partial class DashboardPage : UserControl
{
    private sealed record Kpi(string Icon, Brush Hue, string Label, string Value);

    public DashboardPage()
    {
        InitializeComponent();
        var items = ItemStore.All();
        var currency = SettingsService.Instance.Current.CurrencySymbol;
        string Money(decimal v) => v.ToString("#,0.##") + " " + currency;
        var month = items.Where(i => i.Date.Year == DateTime.Today.Year && i.Date.Month == DateTime.Today.Month).ToList();
        Brush Hue(string key) => (Brush)FindResource(key);

        Kpis.ItemsSource = new[]
        {
            new Kpi("", Hue("HueGold"), Loc.T("L_Dash_Count"), items.Count.ToString("#,0")),
            new Kpi("", Hue("HueCyan"), Loc.T("L_Dash_Total"), Money(items.Sum(i => i.Amount))),
            new Kpi("", Hue("HueViolet"), Loc.T("L_Dash_Month"), Money(month.Sum(i => i.Amount))),
            new Kpi("", Hue("HueEmerald"), Loc.T("L_Dash_Average"), Money(items.Count == 0 ? 0 : Math.Round(items.Average(i => i.Amount), 2))),
        };
        Latest.ItemsSource = items.Take(8).ToList();

        // الحدّ الطيفي يدور فقط حين تكون حركات ويندوز مفعّلة وليس التباين العالي [DS-18] #9.
        if (!SystemParameters.ClientAreaAnimation || SystemParameters.HighContrast)
            Hero.Triggers.Clear();
    }
}
