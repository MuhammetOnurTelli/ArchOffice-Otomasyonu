using System;
using System.Data;
using System.Data.SQLite;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace ArchOffice
{
    public static class TeklifPdf
    {
        
        private const string OfisAdi = "ARCHOFFICE MİMARLIK";

        public static void Olustur(int teklifId, string dosyaYolu)
        {
            DataTable ust = Veriler.Getir(
                @"SELECT p.Ad AS Proje, u.AdSoyad AS Musteri, t.Tarih
                  FROM Teklifler t
                  JOIN Projeler p ON p.Id = t.ProjeId
                  JOIN Musteriler m ON m.Id = p.MusteriId
                  JOIN Kullanicilar u ON u.Id = m.KullaniciId
                  WHERE t.Id = @t", new SQLiteParameter("@t", teklifId));

            DataTable kalem = Veriler.Getir(
                @"SELECT m.Ad, m.Birim, k.Miktar, k.BirimFiyat, k.Tutar
                  FROM TeklifKalemleri k JOIN Malzemeler m ON m.Id = k.MalzemeId
                  WHERE k.TeklifId = @t", new SQLiteParameter("@t", teklifId));

            var belge = new PdfDocument();
            belge.Info.Title = "Teklif";
            PdfPage sayfa = belge.AddPage();
            sayfa.Size = PdfSharp.PageSize.A4;
            XGraphics g = XGraphics.FromPdfPage(sayfa);

            var fBaslik = new XFont("Segoe UI", 20, XFontStyleEx.Bold);
            var fNormal = new XFont("Segoe UI", 10, XFontStyleEx.Regular);
            var fKalin = new XFont("Segoe UI", 10, XFontStyleEx.Bold);
            var kum = new XColor { R = 184, G = 160, B = 136, A = 1 };
            var koyu = XBrushes.Black;

            double sol = 40, sag = sayfa.Width.Point - 40, y = 50;

            g.DrawString(Formlar.AyarForm.OfisAdi(), fBaslik, koyu, sol, y);
            string logoYolu = Formlar.AyarForm.LogoYolu();
            if (logoYolu != "")
            {
                using (XImage logo = XImage.FromFile(logoYolu))
                {
                    double oran = Math.Min(160.0 / logo.PixelWidth, 40.0 / logo.PixelHeight);
                    double w = logo.PixelWidth * oran, h = logo.PixelHeight * oran;
                    g.DrawImage(logo, sag - w, y + 4 - h, w, h);
                }
            }
            y += 10;
            g.DrawLine(new XPen(kum, 2), sol, y, sag, y);
            y += 24;

            g.DrawString("FİYAT TEKLİFİ", fKalin, koyu, sol, y);
            y += 20;
            if (ust.Rows.Count > 0)
            {
                g.DrawString("Müşteri: " + ust.Rows[0]["Musteri"], fNormal, koyu, sol, y); y += 16;
                g.DrawString("Proje: " + ust.Rows[0]["Proje"], fNormal, koyu, sol, y); y += 16;
                g.DrawString("Tarih: " + ust.Rows[0]["Tarih"], fNormal, koyu, sol, y); y += 16;
            }
            y += 14;

            double[] x = { sol, sol + 200, sol + 260, sol + 330, sol + 420 };
            string[] baslik = { "Malzeme", "Birim", "Miktar", "Birim Fiyat", "Tutar" };
            g.DrawRectangle(new XSolidBrush(kum), sol, y - 12, sag - sol, 20);
            for (int i = 0; i < 5; i++) g.DrawString(baslik[i], fKalin, koyu, x[i] + 4, y);
            y += 20;

            double toplam = 0;
            foreach (DataRow r in kalem.Rows)
            {
                g.DrawString(r["Ad"].ToString(), fNormal, koyu, x[0] + 4, y);
                g.DrawString(r["Birim"].ToString(), fNormal, koyu, x[1] + 4, y);
                g.DrawString(Convert.ToDouble(r["Miktar"]).ToString("N2"), fNormal, koyu, x[2] + 4, y);
                g.DrawString(Convert.ToDouble(r["BirimFiyat"]).ToString("N2"), fNormal, koyu, x[3] + 4, y);
                double tutar = Convert.ToDouble(r["Tutar"]);
                g.DrawString(tutar.ToString("N2"), fNormal, koyu, x[4] + 4, y);
                toplam += tutar;
                y += 18;
            }

            y += 6;
            g.DrawLine(new XPen(kum, 1), sol, y, sag, y);
            y += 18;
            g.DrawString("TOPLAM: " + toplam.ToString("N2") + " TL", fKalin, koyu, x[3] - 20, y);

            belge.Save(dosyaYolu);
        }
    }
}