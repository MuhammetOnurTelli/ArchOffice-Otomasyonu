using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    // Ofis adı ve logo ayarları.
    public class AyarForm : Form
    {
        private readonly TextBox txtAd;
        private readonly Label lblLogo;
        private string secilenLogo;

        private static void TabloHazirla()
        {
            Veriler.Calistir("CREATE TABLE IF NOT EXISTS Ayarlar (Anahtar TEXT PRIMARY KEY, Deger TEXT)");
        }

        private static string Oku(string anahtar)
        {
            TabloHazirla();
            DataTable dt = Veriler.Getir("SELECT Deger FROM Ayarlar WHERE Anahtar = @a",
                new SQLiteParameter("@a", anahtar));
            return dt.Rows.Count == 0 ? "" : dt.Rows[0]["Deger"].ToString();
        }

        private static void Yaz(string anahtar, string deger)
        {
            TabloHazirla();
            Veriler.Calistir("INSERT OR REPLACE INTO Ayarlar (Anahtar, Deger) VALUES (@a, @d)",
                new SQLiteParameter("@a", anahtar),
                new SQLiteParameter("@d", deger));
        }

        public static string OfisAdi()
        {
            string ad = Oku("OfisAdi");
            return ad == "" ? "ARCHOFFICE MİMARLIK" : ad;
        }

        // Logo yoksa boş metin döner.
        public static string LogoYolu()
        {
            string dosya = Oku("Logo");
            if (dosya == "") return "";
            string yol = Path.Combine(Application.StartupPath, dosya);
            return File.Exists(yol) ? yol : "";
        }

        public AyarForm()
        {
            Text = "ArchOffice - Ofis Ayarları";
            ClientSize = new Size(520, 260);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var lblAd = new Label { Text = "Ofis adı:", AutoSize = true, Location = new Point(24, 24) };
            txtAd = new TextBox { Location = new Point(24, 56), Width = 472, Text = OfisAdi() };
            var btnLogo = new Button { Text = "Logo Seç", Size = new Size(140, 36), Location = new Point(24, 104) };
            lblLogo = new Label
            {
                Text = LogoYolu() == "" ? "Logo seçilmedi" : "Logo kayıtlı",
                AutoSize = true,
                Location = new Point(180, 112)
            };
            var btnKaydet = new Button { Text = "Kaydet", Size = new Size(140, 40), Location = new Point(204, 196) };
            var btnKapat = new Button { Text = "Kapat", Size = new Size(140, 40), Location = new Point(356, 196) };

            btnLogo.Click += (s, e) => LogoSec();
            btnKaydet.Click += (s, e) => Kaydet();
            btnKapat.Click += (s, e) => Close();
            Controls.AddRange(new Control[] { lblAd, txtAd, btnLogo, lblLogo, btnKaydet, btnKapat });

            var btnYedek = new Button
            {
                Text = "Yedek Al",
                Size = btnKapat.Size,
                Location = new Point(btnLogo.Left, btnKapat.Top)
            };
            btnYedek.Click += (s, e) => Yedekleme.YedekAl();
            Controls.Add(btnYedek);

            Tema.Uygula(this);
        }

        private void LogoSec()
        {
            using (var sec = new OpenFileDialog())
            {
                sec.Filter = "Resim dosyaları|*.png;*.jpg;*.jpeg";
                if (sec.ShowDialog() != DialogResult.OK) return;
                secilenLogo = sec.FileName;
                lblLogo.Text = Path.GetFileName(secilenLogo);
            }
        }

        private void Kaydet()
        {
            if (txtAd.Text.Trim() == "")
            {
                Bildirim.Goster("Ofis adı boş olamaz.");
                return;
            }

            try
            {
                if (secilenLogo != null)
                {
                    // Her seçimde yeni ad: eski dosya kullanımda olsa da kopyalama başarısız olmaz.
                    string dosya = "logo_" + DateTime.Now.Ticks + Path.GetExtension(secilenLogo);
                    File.Copy(secilenLogo, Path.Combine(Application.StartupPath, dosya));
                    Yaz("Logo", dosya);
                    secilenLogo = null;
                }
                Yaz("OfisAdi", txtAd.Text.Trim());
                Bildirim.Goster("Ayarlar kaydedildi.");
            }
            catch (Exception ex)
            {
                Bildirim.Goster("Kaydedilemedi: " + ex.Message);
            }
        }
    }
}
