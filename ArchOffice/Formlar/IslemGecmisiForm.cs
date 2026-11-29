using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    // Yönetici için işlem geçmişi ekranı (tamamen kodla oluşturulur).
    public class IslemGecmisiForm : Form
    {
        private DataGridView dgv;

        public IslemGecmisiForm()
        {
            Text = "ArchOffice - İşlem Geçmişi";
            ClientSize = new Size(1000, 600);
            MinimumSize = new Size(700, 400);
            StartPosition = FormStartPosition.CenterScreen;

            var lblBaslik = new Label { Text = "İşlem Geçmişi", AutoSize = true, Location = new Point(16, 14) };

            dgv = new DataGridView
            {
                Location = new Point(16, 50),
                Size = new Size(ClientSize.Width - 32, ClientSize.Height - 50 - 70),
                ReadOnly = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            int y = ClientSize.Height - 56;
            var btnYenile = new Button { Text = "Yenile", Size = new Size(150, 40), Location = new Point(16, y), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            var btnKapat = new Button { Text = "Kapat", Size = new Size(150, 40), Location = new Point(178, y), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnYenile.Click += (s, e) => Doldur();
            btnKapat.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblBaslik, dgv, btnYenile, btnKapat });
            Tema.Uygula(this);

            lblBaslik.Font = Tema.Baslik;
            lblBaslik.ForeColor = Tema.Altin;
            Arama.Ekle(dgv);
            CsvAktar.ButonEkle(dgv, new Point(lblBaslik.Right + 20, lblBaslik.Top + (lblBaslik.Height - 28) / 2), "IslemGecmisi");

            Load += (s, e) => Doldur();
        }

        private void Doldur()
        {
            IslemGecmisi.TabloHazirla();
            dgv.DataSource = Veriler.Getir(
                "SELECT Zaman, KullaniciAdi AS Kullanici, Eylem, Ayrinti FROM IslemGecmisi ORDER BY Id DESC LIMIT 500");
        }
    }
}
