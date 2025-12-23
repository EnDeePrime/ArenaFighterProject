using SQLite;
using UnityEngine;
using System.IO;

public static class GameDatabase
{
    static SQLiteConnection db;

    static void Init()
    {
        if (db != null) return;

        string path = Path.Combine(Application.persistentDataPath, "game.db");
        db = new SQLiteConnection(path);
        db.CreateTable<KillRecord>();
    }

    public static void AddKill()
    {
        Init();
        db.Insert(new KillRecord { time = System.DateTime.Now.ToString() });
    }
}

public class KillRecord
{
    [PrimaryKey, AutoIncrement]
    public int id { get; set; }
    public string time { get; set; }
}
