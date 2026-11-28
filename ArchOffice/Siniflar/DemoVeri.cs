using System.Data;
using System.Data.SQLite;

namespace ArchOffice
{
    public static class DemoVeri
    {
        // Demo projeleri yalnızca bir kez eklenir (Ad "[Demo]" ile başlar).
        public static void Ekle()

        {// Önceki hatadan kalan çift demo kayıtlarını temizle (her Ad için en eski kayıt kalır)
            string tekrar = "SELECT Id FROM Projeler WHERE substr(Ad, 1, 6) = '[Demo]' AND Id NOT IN (SELECT MIN(Id) FROM Projeler WHERE substr(Ad, 1, 6) = '[Demo]' GROUP BY Ad)";
            Veriler.Calistir("DELETE FROM Odemeler WHERE ProjeId IN (" + tekrar + ")");
            Veriler.Calistir("DELETE FROM Projeler WHERE Id IN (" + tekrar + ")");
            Veriler.Calistir("DELETE FROM Odemeler WHERE Aciklama = 'Demo ödeme' AND Id NOT IN (SELECT MIN(Id) FROM Odemeler WHERE Aciklama = 'Demo ödeme' GROUP BY ProjeId, Tutar, Tarih)");

            if (Veriler.Getir("SELECT Id FROM Projeler WHERE substr(Ad, 1, 6) = '[Demo]'").Rows.Count > 0) return;

            DataTable m = Veriler.Getir("SELECT Id FROM Musteriler ORDER BY Id LIMIT 1");
            DataTable a = Veriler.Getir("SELECT Id FROM Kullanicilar WHERE KullaniciAdi = 'selim'");
            if (m.Rows.Count == 0) return;
            int musteriId = System.Convert.ToInt32(m.Rows[0]["Id"]);
            object mimarId = a.Rows.Count > 0 ? a.Rows[0]["Id"] : System.DBNull.Value;

            string[,] projeler =
            {
                { "[Demo] Kadıköy Daire Tadilatı", "Konut",       "120", "450000",  "Onay Bekliyor", "2026-11-20", "2027-02-20" },
                { "[Demo] Çekmeköy Villa",         "Villa",       "320", "2800000", "Onaylandı",     "2026-09-15", "2027-06-30" },
                { "[Demo] Ataşehir Ofis Katı",     "Ticari",      "540", "1900000", "Onaylandı",     "2026-10-05", "2027-03-15" },
                { "[Demo] Moda Butik Otel Lobisi", "İç Mekan",    "180", "950000",  "Reddedildi",    "2026-10-28", "2027-01-30" },
                { "[Demo] Tarihi Yalı Restorasyonu","Restorasyon","410", "3600000", "Onay Bekliyor", "2026-11-25", "2027-09-01" }
            };

            for (int i = 0; i < projeler.GetLength(0); i++)
            {
                Veriler.Calistir(
                    "INSERT INTO Projeler (MusteriId, MimarId, Ad, Tur, Alan_m2, Butce, Durum, BaslangicTarihi, TeslimTarihi) VALUES (@m, @mi, @ad, @tur, @al, @b, @d, @bt, @tt)",
                    new SQLiteParameter("@m", musteriId),
                    new SQLiteParameter("@mi", mimarId),
                    new SQLiteParameter("@ad", projeler[i, 0]),
                    new SQLiteParameter("@tur", projeler[i, 1]),
                    new SQLiteParameter("@al", double.Parse(projeler[i, 2])),
                    new SQLiteParameter("@b", double.Parse(projeler[i, 3])),
                    new SQLiteParameter("@d", projeler[i, 4]),
                    new SQLiteParameter("@bt", projeler[i, 5]),
                    new SQLiteParameter("@tt", projeler[i, 6]));
            }

            // Aylık ödeme grafiği için farklı aylarda ödemeler (Onaylandı projelere)
            string[,] odemeler =
            {
                { "[Demo] Çekmeköy Villa",     "300000", "2026-09-20", "Avans" },
                { "[Demo] Çekmeköy Villa",     "250000", "2026-10-18", "Taksit" },
                { "[Demo] Ataşehir Ofis Katı", "180000", "2026-10-10", "Avans" },
                { "[Demo] Çekmeköy Villa",     "200000", "2026-12-05", "Taksit" },
                { "[Demo] Ataşehir Ofis Katı", "150000", "2026-12-12", "Taksit" }
            };

            for (int i = 0; i < odemeler.GetLength(0); i++)
            {
                DataTable p = Veriler.Getir("SELECT Id FROM Projeler WHERE Ad = @ad",
                    new SQLiteParameter("@ad", odemeler[i, 0]));
                Veriler.Calistir(
                    "INSERT INTO Odemeler (ProjeId, MusteriId, Tutar, Tarih, Tur, Aciklama) VALUES (@p, @m, @t, @d, @tur, @a)",
                    new SQLiteParameter("@p", p.Rows[0]["Id"]),
                    new SQLiteParameter("@m", musteriId),
                    new SQLiteParameter("@t", double.Parse(odemeler[i, 1])),
                    new SQLiteParameter("@d", odemeler[i, 2]),
                    new SQLiteParameter("@tur", odemeler[i, 3]),
                    new SQLiteParameter("@a", "Demo ödeme"));
            }
        }
    }
}
