using IrimieMaraLab7.Data;
using IrimieMaraLab7.Models;
using System.Net;

namespace IrimieMaraLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value) && value is ShopList slist)
            BindingContext = slist;
        else
            BindingContext = new ShopList();
    }

    // primeste parametrii trasmisi prin GoToAsync
    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete", "Introduceti descrierea listei de cumparaturi", "OK");
            return;
        }

        if (!decimal.TryParse(budgetEntry.Text, out decimal budget) || budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introdu un buget mai mare decât zero.",
                "OK");
            return;
        }

        slist.Budget = budget;
        slist.Date = DateTime.Now;

        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            await DisplayAlertAsync("Eroare", $"Există deja o listă cu această descriere.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Eroare", $"Lista nu a putu fi salvata: {ex.Message}", "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var shoplist = (ShopList)BindingContext;

        if (shoplist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare", $"Stergeti lista {shoplist.Description}?", "Da", "Nu");
            if (!confirm)
                return;
            try
            {
                await service.DeleteShopListAsync(shoplist);

            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync("Eroare", $"Lista nu a putut fi stearsa: {ex.Message}", "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}