using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using StarterApp.Helpers;
using StarterApp.Services;
using StarterApp.Views.Dialogs;

namespace StarterApp.Views.Pages;

public partial class ItemsPage : UserControl
{
    public ItemsPage()
    {
        InitializeComponent();
        List.EmptyActionCommand = new RelayCommand(() => OnAdd(this, new RoutedEventArgs()));
        Reload();
    }

    private void Reload()
    {
        var term = SearchBox.Text.Trim();
        var rows = ItemStore.All().Where(i => term.Length == 0
            || i.Title.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || Loc.T($"E_ItemCategory_{i.Category}").Contains(term, StringComparison.CurrentCultureIgnoreCase)).ToList();
        Table.ItemsSource = rows;
        List.ItemCount = rows.Count;
    }

    private void OnSearch(object sender, TextChangedEventArgs e) => Reload();

    private void OnAdd(object sender, RoutedEventArgs e) => Edit(new Item());

    private void OnEdit(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is Item item) Edit(item);
    }

    private void OnEditRow(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Table.SelectedItem is Item item) Edit(item);
    }

    private void Edit(Item item)
    {
        var dialog = new ItemDialog(item);
        if (dialog.ShowDialog() != true) return;
        ItemStore.Save(dialog.Result);
        ToastHost.Show(Loc.T("L_Saved"), ToastKind.Success);
        Reload();
    }

    private void OnDelete(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is not Item item) return;
        if (new ConfirmDialog(Loc.T("L_Delete"), Loc.T("L_DeleteConfirm", item.Title)).ShowDialog() != true) return;
        ItemStore.Delete(item.Id);
        ToastHost.Show(Loc.T("L_Deleted"), ToastKind.Success);
        Reload();
    }
}
