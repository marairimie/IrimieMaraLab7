using System;
using System.Collections.Generic;
using System.Text;

namespace IrimieMaraLab7.Data;

public static class Constants
{
    public const string DatabaseFinename = "ShoppingList.db3";

    public const SQLite.SQLiteOpenFlags Flags =
        SQLite.SQLiteOpenFlags.ReadWrite | // deschide baza de date pentru citire si scriere
        SQLite.SQLiteOpenFlags.Create | // creeaza baza de date daca nu exista
        SQLite.SQLiteOpenFlags.SharedCache; //permite accesul din mai multe fire de executie

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFinename);
}
