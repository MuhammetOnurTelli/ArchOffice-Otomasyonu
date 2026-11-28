using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace ArchOffice
{
    // Proje dosyalarını (çizim, PDF, fotoğraf) sürümleriyle saklar.
    public static class DosyaDeposu
    {
        private static void TabloHazirla()
        {
            Veriler.Calistir(
                @"CREATE TABLE IF NOT EXISTS ProjeDosyalari (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProjeId INTEGER NOT NULL REFERENCES Projeler(Id),
                    DosyaAdi TEXT NOT NULL,
                    Surum INTEGER NOT NULL,
                    KayitYolu TEXT NOT NULL,
                    YukleyenId INTEGER REFERENCES Kullanicilar(Id),
                    Tarih TEXT)");
        }

        // Dosyayı programın klasörüne kopyalar. Aynı adlı dosya varsa sürüm artar.
        public static int Ekle(int projeId, string kaynakYol)
        {
            TabloHazirla();
            string ad = Path.GetFileName(kaynakYol);

            DataTable dt = Veriler.Getir(
                "SELECT IFNULL(MAX(Surum), 0) AS Son FROM ProjeDosyalari WHERE ProjeId = @p AND DosyaAdi = @a COLLATE NOCASE",
                new SQLiteParameter("@p", projeId),
                new SQLiteParameter("@a", ad));
            int surum = Convert.ToInt32(dt.Rows[0]["Son"]) + 1;

            string goreliYol = Path.Combine("Dosyalar", projeId.ToString(),
                Path.GetFileNameWithoutExtension(ad) + "_v" + surum + Path.GetExtension(ad));
            string tamYol = Path.Combine(Application.StartupPath, goreliYol);

            Directory.CreateDirectory(Path.GetDirectoryName(tamYol));
            File.Copy(kaynakYol, tamYol, false);

            Veriler.Calistir(
                "INSERT INTO ProjeDosyalari (ProjeId, DosyaAdi, Surum, KayitYolu, YukleyenId, Tarih) VALUES (@p, @a, @s, @y, @u, @t)",
                new SQLiteParameter("@p", projeId),
                new SQLiteParameter("@a", ad),
                new SQLiteParameter("@s", surum),
                new SQLiteParameter("@y", goreliYol),
                new SQLiteParameter("@u", CurrentUser.Id),
                new SQLiteParameter("@t", DateTime.Now.ToString("yyyy-MM-dd")));

            return surum;
        }

        public static DataTable Listele(int projeId)
        {
            TabloHazirla();
            return Veriler.Getir(
                @"SELECT d.Id, d.DosyaAdi, d.Surum, d.Tarih, u.AdSoyad AS Yukleyen, d.KayitYolu
                  FROM ProjeDosyalari d
                  LEFT JOIN Kullanicilar u ON d.YukleyenId = u.Id
                  WHERE d.ProjeId = @p
                  ORDER BY d.DosyaAdi, d.Surum DESC",
                new SQLiteParameter("@p", projeId));
        }
        // Dosyayı diskten ve kayıttan siler. Dosya diskte yoksa sadece kaydı siler.
        public static void Sil(int id, string goreliYol)
        {
            string tamYol = TamYol(goreliYol);
            if (File.Exists(tamYol)) File.Delete(tamYol);
            Veriler.Calistir("DELETE FROM ProjeDosyalari WHERE Id = @i", new SQLiteParameter("@i", id));
        }

        public static string TamYol(string goreliYol)
        {
            return Path.Combine(Application.StartupPath, goreliYol);
        }
    }
}
