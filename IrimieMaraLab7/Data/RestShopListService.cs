using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;
using IrimieMaraLab7.Models;
using System.Net;

namespace IrimieMaraLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;
    
    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET api/shoplists -> 200 OK + listele in format JSON
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists") ?? [];
    }

    // lista noua (ID=0) -> POST; lista existenta -> PUT
    public async Task SaveShopListAsync(ShopList shopList)
    {
        HttpResponseMessage response = shopList.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", shopList)
            : await client.PutAsJsonAsync($"api/shoplists/{shopList.ID}", shopList);

        if(response.StatusCode == HttpStatusCode.Conflict)
        {
            throw new HttpRequestException("Există deja o listă cu această descriere.", null, HttpStatusCode.Conflict);
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE api/shoplists/{id} -> 204 No Content
    public async Task DeleteShopListAsync(ShopList shopList)
    {
        HttpResponseMessage response = await client.DeleteAsync($"api/shoplists/{shopList.ID}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={Uri.EscapeDataString(text)}")
            ?? [];
    }
}
