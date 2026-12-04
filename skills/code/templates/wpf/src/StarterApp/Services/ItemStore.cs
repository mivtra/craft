using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;

namespace StarterApp.Services;

/// <summary>
/// Sample category: each one has an icon and a hue, shown as an icon + label cell whose
/// icons line up in one vertical line [DS-12] #6. Replace with the product's own lookup.
/// </summary>
public enum ItemCategory { Transport, Food, Education, Telecom, Health, Other }

public sealed class Item
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Title { get; set; } = "";
    public ItemCategory Category { get; set; } = ItemCategory.Other;
    public decimal Amount { get; set; }
    public string Notes { get; set; } = "";

    [JsonIgnore]
    public string CategoryIcon => Category switch
    {
        ItemCategory.Transport => "",
        ItemCategory.Food => "",
        ItemCategory.Education => "",
        ItemCategory.Telecom => "",
        ItemCategory.Health => "",
        _ => "",
    };

    [JsonIgnore]
    public Brush CategoryHue => (Brush)Application.Current.FindResource(Category switch
    {
        ItemCategory.Transport => "HueTeal",
        ItemCategory.Food => "HueGreen",
        ItemCategory.Education => "HuePurple",
        ItemCategory.Telecom => "HueBlue",
        ItemCategory.Health => "HuePink",
        _ => "HueSlate",
    });

}

/// <summary>
/// Placeholder storage (JSON in the data folder) so the starter runs with no database.
/// A real product replaces this class with its repository (SQLite / PostgreSQL / SQL Server)
/// and keeps the same methods, so the pages do not change.
/// </summary>
public static class ItemStore
{
    private static readonly string File_ = Path.Combine(AppInfo.DataFolder, "items.json");
    private static List<Item>? _items;

    public static IReadOnlyList<Item> All() => Load().OrderByDescending(i => i.Date).ThenByDescending(i => i.Id).ToList();

    public static void Save(Item item)
    {
        var items = Load();
        if (item.Id == 0)
        {
            item.Id = items.Count == 0 ? 1 : items.Max(i => i.Id) + 1;
            items.Add(item);
        }
        else
        {
            var index = items.FindIndex(i => i.Id == item.Id);
            if (index >= 0) items[index] = item; else items.Add(item);
        }
        Persist(items);
    }

    public static void Delete(int id)
    {
        var items = Load();
        items.RemoveAll(i => i.Id == id);
        Persist(items);
    }

    /// <summary>Demo data on first run [PRD-4], so every screen shows something real.</summary>
    private static List<Item> Load()
    {
        if (_items is not null) return _items;
        if (File.Exists(File_))
        {
            try { return _items = JsonSerializer.Deserialize<List<Item>>(File.ReadAllText(File_)) ?? new(); }
            catch (JsonException ex) { AppLog.Error("Items.Load", ex); }
        }
        var today = DateTime.Today;
        _items = new List<Item>
        {
            new() { Id = 1, Date = today, Title = Helpers.Loc.IsArabic ? "وقود" : "Fuel", Category = ItemCategory.Transport, Amount = 120 },
            new() { Id = 2, Date = today.AddDays(-1), Title = Helpers.Loc.IsArabic ? "مقاضي البيت" : "Groceries", Category = ItemCategory.Food, Amount = 340.5m },
            new() { Id = 3, Date = today.AddDays(-2), Title = Helpers.Loc.IsArabic ? "رسوم دورة" : "Course fee", Category = ItemCategory.Education, Amount = 900 },
            new() { Id = 4, Date = today.AddDays(-3), Title = Helpers.Loc.IsArabic ? "اشتراك الإنترنت" : "Internet", Category = ItemCategory.Telecom, Amount = 299 },
            new() { Id = 5, Date = today.AddDays(-5), Title = Helpers.Loc.IsArabic ? "صيدلية" : "Pharmacy", Category = ItemCategory.Health, Amount = 85 },
            new() { Id = 6, Date = today.AddDays(-6), Title = Helpers.Loc.IsArabic ? "هدية" : "Gift", Category = ItemCategory.Other, Amount = 150 },
        };
        Persist(_items);
        return _items;
    }

    private static void Persist(List<Item> items)
    {
        Directory.CreateDirectory(AppInfo.DataFolder);
        var temp = File_ + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true }));
        File.Move(temp, File_, overwrite: true);
    }
}
