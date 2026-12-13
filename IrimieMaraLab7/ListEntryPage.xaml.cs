using IrimieMaraLab7.Data;
using IrimieMaraLab7.Models;

namespace IrimieMaraLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshListsAsync(searchBar.Text);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await RefreshListsAsync(e.NewTextValue);
    }

    async Task RefreshListsAsync(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            collectionView.ItemsSource = await database.GetShopListsAsync();
            return;
        }

        collectionView.ItemsSource = await database.SearchShopListsAsync(text);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}