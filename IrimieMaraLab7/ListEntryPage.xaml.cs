using IrimieMaraLab7.Data;
using IrimieMaraLab7.Models;
using Microsoft.Maui.Controls.PlatformConfiguration.WindowsSpecific;

namespace IrimieMaraLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fara conexiune", "Verificati conexiunea la internet", "OK");
            return;
        }
        try
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Eroare", $"Listele nu au putut fi incarcate: {ex.Message}", "OK");
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await RefreshListsAsync(e.NewTextValue);
    }

    async Task RefreshListsAsync(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            collectionView.ItemsSource = await service.GetShopListsAsync();
            return;
        }

        collectionView.ItemsSource = await service.SearchShopListsAsync(text);
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await RefreshListsAsync(searchBar.Text);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare", $"Listele nu au putut fi actualizate: {ex.Message}","OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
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
        if (e.CurrentSelection.FirstOrDefault() is not ShopList shoplist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = shoplist
        });
    }
}