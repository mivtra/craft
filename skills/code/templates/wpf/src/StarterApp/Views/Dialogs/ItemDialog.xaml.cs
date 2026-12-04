using System;
using System.Globalization;
using System.Windows;
using StarterApp.Services;

namespace StarterApp.Views.Dialogs;

public partial class ItemDialog : DialogBase
{
    public Item Result { get; private set; }

    public ItemDialog(Item item)
    {
        InitializeComponent();
        Result = new Item { Id = item.Id, Date = item.Date, Title = item.Title, Category = item.Category, Amount = item.Amount, Notes = item.Notes };
        CategoryBox.ItemsSource = Enum.GetValues<ItemCategory>();
        TitleBox.Text = Result.Title;
        AmountBox.Text = Result.Id == 0 ? "" : Result.Amount.ToString(CultureInfo.InvariantCulture);
        DateBox.SelectedDate = Result.Date;
        CategoryBox.SelectedItem = Result.Category;
        NotesBox.Text = Result.Notes;
        Loaded += (_, _) => TitleBox.Focus();
    }

    /// <summary>In-place validation: every invalid field shows its message; focus goes to the first.</summary>
    private void OnSave(object sender, RoutedEventArgs e)
    {
        var titleOk = TitleBox.Text.Trim().Length > 0;
        var amountOk = decimal.TryParse(AmountBox.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) && amount > 0;
        TitleError.Visibility = titleOk ? Visibility.Collapsed : Visibility.Visible;
        AmountError.Visibility = amountOk ? Visibility.Collapsed : Visibility.Visible;
        if (!titleOk) { TitleBox.Focus(); return; }
        if (!amountOk) { AmountBox.Focus(); return; }

        Result.Title = TitleBox.Text.Trim();
        Result.Amount = amount;
        Result.Date = DateBox.SelectedDate ?? DateTime.Today;
        Result.Category = CategoryBox.SelectedItem is ItemCategory c ? c : ItemCategory.Other;
        Result.Notes = NotesBox.Text.Trim();
        DialogResult = true;
    }
}
