using IrimieMaraLab7.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace IrimieMaraLab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;

    // creeaza conexiunea si tabelul la prima utilizare
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await database.CreateTableAsync<ShopList>();
        return database;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .OrderByDescending(s => s.Date)
                       .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .Where(s => s.ID == id)
                       .FirstOrDefaultAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
                       .Where(list => list.Description.Contains(text))
                       .OrderByDescending(list => list.Date)
                       .ToListAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return slist.ID != 0
            ? await db.UpdateAsync(slist)
            : await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(slist);
    }
}
