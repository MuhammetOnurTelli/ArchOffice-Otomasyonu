using System;
using System.Data.SQLite;

namespace ArchOffice
{
    // Önemli işlemleri (kim, ne zaman, ne yaptı) veritabanına kaydeder.
    public static class IslemGecmisi
    {
        public static void TabloHazirla()
        {
            Veriler.Calistir(
                @"CREATE TABLE IF NOT EXISTS IslemGecmisi (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Zaman TEXT NOT NULL,
                    KullaniciAdi TEXT,
                    Eylem TEXT NOT NULL,
                    Ayrinti TEXT)");
        }

        public static void Kaydet(string eylem, string ayrinti = "")
        {
            try
            {
                Veriler.Calistir(
                    "INSERT INTO IslemGecmisi (Zaman, KullaniciAdi, Eylem, Ayrinti) VALUES (@z, @k, @e, @a)",
                    new SQLiteParameter("@z", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
                    new SQLiteParameter("@k", CurrentUser.KullaniciAdi ?? "-"),
                    new SQLiteParameter("@e", eylem),
                    new SQLiteParameter("@a", ayrinti));
            }
            catch
            {
                // Kayıt hatası uygulamayı durdurmamalı.
            }
        }
    }
}
