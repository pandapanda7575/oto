using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace KirtasiyeOtomasyonu;

public static class DatabaseHelper
{
    private static string DbPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Kirtasiye.db");
    public static string ConnectionString => $"Data Source={DbPath}";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(ConnectionString);
    }

    public static void InitializeDatabase()
    {
        using var connection = GetConnection();
        connection.Open();

        // Urunler tablosu
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Urunler (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    UrunAdi     TEXT    NOT NULL,
                    Kategori    TEXT    NOT NULL,
                    Fiyat       REAL    NOT NULL,
                    StokMiktari INTEGER NOT NULL,
                    Barkod      TEXT    DEFAULT '',
                    FotoPath    TEXT    DEFAULT ''
                );";
            cmd.ExecuteNonQuery();
        }

        // Satislar tablosu
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Satislar (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    UrunId       INTEGER NOT NULL,
                    UrunAdi      TEXT    NOT NULL,
                    Adet         INTEGER NOT NULL,
                    ToplamTutar  REAL    NOT NULL,
                    Tarih        TEXT    NOT NULL,
                    KullaniciAdi TEXT    DEFAULT '',
                    FOREIGN KEY(UrunId) REFERENCES Urunler(Id)
                );";
            cmd.ExecuteNonQuery();
        }

        // Kullanicilar tablosu
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Kullanicilar (
                    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    KullaniciAdi TEXT NOT NULL UNIQUE,
                    Sifre        TEXT NOT NULL,
                    Yetki        TEXT NOT NULL DEFAULT 'Kullanici'
                );";
            cmd.ExecuteNonQuery();
        }

        // Migration: Mevcut tablolara eksik kolonları ekle
        MigrateDatabase(connection);

        // Varsayılan admin kullanıcı (yoksa ekle)
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre, Yetki)
                VALUES ('admin', 'admin123', 'Admin');";
            cmd.ExecuteNonQuery();
        }

        // Örnek ürün verisi (barkod çakışması olmayan ürünleri ekle)
        SeedSampleData(connection);
    }

    private static void SeedSampleData(SqliteConnection connection)
    {
        // Tüm ürünler barkod ile tanımlanır.
        // INSERT OR IGNORE çalışması için geçici UNIQUE index oluşturuluyor.
        using (var idx = connection.CreateCommand())
        {
            idx.CommandText = "CREATE UNIQUE INDEX IF NOT EXISTS idx_barkod ON Urunler(Barkod) WHERE Barkod != ''";
            idx.ExecuteNonQuery();
        }

        var urunler = new[]
        {
            // İlk 10 ürün
            ("Kurşun Kalem",      "Kalem",     5.50,  200, "8690000000001"),
            ("Tükenmez Kalem",    "Kalem",     7.90,  150, "8690000000002"),
            ("Silgi",             "Silgi",     3.25,  300, "8690000000003"),
            ("Cetvel",            "Çizim",    12.00,   80, "8690000000004"),
            ("Makas",             "Kesici",   18.50,   60, "8690000000005"),
            ("Yapıştırıcı",       "Tutkal",    9.75,  120, "8690000000006"),
            ("Dosya",             "Klasör",  15.00,  100, "8690000000007"),
            ("Zımba Makinesi",    "Büro",     45.00,   40, "8690000000008"),
            ("Ataş Kutusu",       "Büro",      8.00,   90, "8690000000009"),
            ("Çizgili Defter",    "Defter",   22.50,   75, "8690000000010"),
            // Ek 10 ürün
            ("Boya Kalemi Seti",  "Boya",     35.00,   50, "8690000000011"),
            ("Suluboya Seti",     "Boya",     55.00,   30, "8690000000012"),
            ("Resim Defteri",     "Defter",   28.00,   45, "8690000000013"),
            ("Pergel",            "Çizim",    24.90,   35, "8690000000014"),
            ("Fosforlu Kalem",    "Kalem",     6.50,  180, "8690000000015"),
            ("Aktarış Kâğıdı",    "Kâğıt",     4.00,  250, "8690000000016"),
            ("Yazı Tahtası",      "Tahta",   120.00,   15, "8690000000017"),
            ("Kalem Kutusu",      "Aksesuar", 32.00,   55, "8690000000018"),
            ("Bant Rulo",         "Bant",      9.00,  110, "8690000000019"),
            ("Sarı Yapışkan Not",  "Kağıt",    14.50,   85, "8690000000020")
        };

        using var tr = connection.BeginTransaction();
        foreach (var (ad, kategori, fiyat, stok, barkod) in urunler)
        {
            using var cmd = connection.CreateCommand();
            cmd.Transaction = tr;
            cmd.CommandText = @"
                INSERT OR IGNORE INTO Urunler (UrunAdi, Kategori, Fiyat, StokMiktari, Barkod, FotoPath)
                VALUES (@ad, @kat, @fiyat, @stok, @barkod, '')";
            cmd.Parameters.AddWithValue("@ad",     ad);
            cmd.Parameters.AddWithValue("@kat",    kategori);
            cmd.Parameters.AddWithValue("@fiyat",  fiyat);
            cmd.Parameters.AddWithValue("@stok",   stok);
            cmd.Parameters.AddWithValue("@barkod", barkod);
            cmd.ExecuteNonQuery();
        }
        tr.Commit();
    }

    private static void MigrateDatabase(SqliteConnection connection)
    {
        TryAlterTable(connection, "ALTER TABLE Urunler ADD COLUMN Barkod TEXT DEFAULT ''");
        TryAlterTable(connection, "ALTER TABLE Urunler ADD COLUMN FotoPath TEXT DEFAULT ''");
        TryAlterTable(connection, "ALTER TABLE Satislar ADD COLUMN KullaniciAdi TEXT DEFAULT ''");
    }

    private static void TryAlterTable(SqliteConnection connection, string sql)
    {
        try
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
        catch { /* Kolon zaten mevcut */ }
    }
}
