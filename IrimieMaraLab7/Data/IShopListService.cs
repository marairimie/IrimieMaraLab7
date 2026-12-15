using System;
using System.Collections.Generic;
using System.Text;
using IrimieMaraLab7.Models;

namespace IrimieMaraLab7.Data;
public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task SaveShopListAsync(ShopList shopList);
    Task DeleteShopListAsync(ShopList shopList);
    Task<List<ShopList>> SearchShopListsAsync(string text);
}
