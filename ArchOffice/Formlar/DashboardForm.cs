using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    public class DashboardForm : Form
    {
        private Label lblAktif, lblGeciken, lblKalan, lblTalep;
        private DataGridView dgv;

        public DashboardForm()
        {
            Text = "ArchOffice - Yönetici Ana Ekranı";
            ClientSize = new Size(1100, 650);
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(16);

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };

            var alt = new Panel { Dock = DockStyle.Bottom, Height = 56 };
            var btnKullanici = new Button { Text = "Kullanıcılar", Size = new Size(170, 40), Location = new Point(0, 12) };
            var btnYenile = new Button { Text = "Yenile", Size = new Size(170, 40), Location = new Point(182, 12) };
            var btnCikis = new Button { Text = "Çıkış", Size = new Size(170, 40), Location = new Point(364, 12) };
            btnKullanici.Click += (s, e) => new YoneticiForm().ShowDialog();
            btnYenile.Click += (s, e) => Doldur();
            btnCikis.Click += (s, e) => Close();
            alt.Controls.AddRange(new Control[] { btnKullanici, btnYenile, btnCikis });
            var btnAyar = new Button
            {
                Text = "Ayarlar",
                Size = btnCikis.Size,
                Location = new Point(btnCikis.Right + (btnCikis.Left - btnYenile.Right), btnCikis.Top)
            };
            btnAyar.Click += (s, e) => new AyarForm().ShowDialog();
            alt.Controls.Add(btnAyar);

            var btnGecmis = new Button
            {
                Text = "İşlem Geçmişi",
                Size = btnCikis.Size,
                Location = new Point(btnAyar.Right + (btnCikis.Left - btnYenile.Right), btnCikis.Top)
            };
            btnGecmis.Click += (s, e) => new IslemGecmisiForm().ShowDialog();
            alt.Controls.Add(btnGecmis);

            var kartlar = new TableLayoutPanel { Dock = DockStyle.Top, Height = 120, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++) kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            kartlar.Controls.Add(Kart("Aktif proje", out lblAktif), 0, 0);
            kartlar.Controls.Add(Kart("Geciken görev", out lblGeciken), 1, 0);
            kartlar.Controls.Add(Kart("Kalan tahsilat (TL)", out lblKalan), 2, 0);
            kartlar.Controls.Add(Kart("Bekleyen talep", out lblTalep), 3, 0);

            var baslik = new Label { Text = "Ofis Özeti", Dock = DockStyle.Top, Height = 44, Font = Tema.Baslik };

            Controls.Add(dgv);
            Controls.Add(alt);
            Controls.Add(kartlar);
            Controls.Add(baslik);

            Tema.Uygula(this);
            foreach (var l in new[] { lblAktif, lblGeciken, lblKalan, lblTalep })
            {
                l.ForeColor = Tema.Altin;
                l.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            }
            Load += (s, e) => Doldur();
            Shown += (s, e) =>
            {
                VadeForm.TabloHazirla();
                var dt = Veriler.Getir(
                    @"SELECT p.Ad, v.Tutar, v.VadeTarihi, v.VadeTarihi < date('now','localtime') AS Gecikti
          FROM OdemeVadeleri v JOIN Projeler p ON p.Id = v.ProjeId
          WHERE v.Odendi = 0 AND v.VadeTarihi <= date('now','localtime','+7 day')
          ORDER BY v.VadeTarihi");
                if (dt.Rows.Count == 0) return;

                string mesaj = "";
                foreach (DataRow r in dt.Rows)
                    mesaj += (Convert.ToInt32(r["Gecikti"]) == 1 ? "GECİKTİ: " : "Yaklaşıyor: ")
                           + r["Ad"] + " - " + Convert.ToDouble(r["Tutar"]).ToString("N0")
                           + " TL (" + r["VadeTarihi"] + ")\n";
                Bildirim.Goster(mesaj, "Ödeme Hatırlatması");
            };
        }

        private Panel Kart(string ad, out Label deger)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Yuzey, Margin = new Padding(0, 0, 12, 12), Padding = new Padding(14) };
            deger = new Label { Dock = DockStyle.Top, Height = 54, Text = "0" };
            var etiket = new Label { Dock = DockStyle.Top, Height = 24, Text = ad, ForeColor = Tema.Soluk };
            p.Controls.Add(etiket);
            p.Controls.Add(deger);
            return p;
        }

        private static double Sayi(string sql)
        {
            return Convert.ToDouble(Veriler.Getir(sql).Rows[0][0]);
        }

        private void Doldur()
        {
            lblAktif.Text = Sayi("SELECT COUNT(*) FROM Projeler WHERE Durum = 'Onaylandı'").ToString("N0");
            lblGeciken.Text = Sayi("SELECT COUNT(*) FROM Gorevler WHERE Durum <> 'Tamamlandı' AND SonTarih < date('now')").ToString("N0");
            lblKalan.Text = Sayi(
                @"SELECT IFNULL((SELECT SUM(Butce) FROM Projeler WHERE Durum = 'Onaylandı'), 0)
                       - IFNULL((SELECT SUM(Tutar) FROM Odemeler
                                 WHERE ProjeId IN (SELECT Id FROM Projeler WHERE Durum = 'Onaylandı')), 0)").ToString("N0");
            lblTalep.Text = Sayi("SELECT COUNT(*) FROM Talepler WHERE Durum = 'Beklemede'").ToString("N0");

            dgv.DataSource = Veriler.Getir(
                @"SELECT * FROM (
                    SELECT 'Görev' AS Tur, g.Baslik AS Baslik, p.Ad AS Proje, g.SonTarih AS Tarih
                      FROM Gorevler g JOIN Projeler p ON p.Id = g.ProjeId
                     WHERE g.Durum <> 'Tamamlandı'
                    UNION ALL
                    SELECT 'Aşama', a.AsamaAdi, p.Ad, a.PlanBitis
                      FROM ProjeAsamalari a JOIN Projeler p ON p.Id = a.ProjeId
                     WHERE a.Tamamlandi = 0)
                  ORDER BY Tarih LIMIT 15");
        }
    }
}