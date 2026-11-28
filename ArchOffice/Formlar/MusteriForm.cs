using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SQLite;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    public partial class MusteriForm : Form
    {
        public MusteriForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
            Arama.Ekle(dgvProjeler);

            lblHosgeldin.Font = Tema.Baslik;
            lblHosgeldin.ForeColor = Tema.Altin;

            dgvProjeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            foreach (Control c in new Control[] { btnYeniProje, btnYenile, btnCikis, btnTakip, btnTalep })
                c.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            KartlariEkle();

        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MusteriForm_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = "Hoş geldiniz, " + CurrentUser.AdSoyad;
            ProjeleriYukle();
        }
        private void ProjeleriYukle()
        {
            dgvProjeler.DataSource = Veriler.Getir(
                "SELECT p.Id, p.Ad, p.Tur, p.Alan_m2, p.Butce, p.Durum FROM Projeler p JOIN Musteriler m ON p.MusteriId = m.Id WHERE m.KullaniciId = @id",
                new SQLiteParameter("@id", CurrentUser.Id));
            KartlariDoldur();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            ProjeleriYukle();
        }

        private void btnYeniProje_Click(object sender, EventArgs e)
        {
            new ProjeTalebiForm().ShowDialog();
            ProjeleriYukle();
        }

        private void btnTakip_Click(object sender, EventArgs e)
        {
            new MusteriTakipForm().ShowDialog();
        }

        private void btnTalep_Click(object sender, EventArgs e)
        {
            new MusteriTalepForm().ShowDialog();
        }
        private Label lblKProje, lblKOdenen, lblKKalan, lblKTalep;

        private void KartlariEkle()
        {
            int yuk = 84;
            var tablo = new TableLayoutPanel
            {
                ColumnCount = 4,
                RowCount = 1,
                Location = dgvProjeler.Location,
                Size = new Size(dgvProjeler.Width, yuk),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            for (int i = 0; i < 4; i++) tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            tablo.Controls.Add(Kart("Projelerim", out lblKProje), 0, 0);
            tablo.Controls.Add(Kart("Ödediğim (TL)", out lblKOdenen), 1, 0);
            tablo.Controls.Add(Kart("Kalan borç (TL)", out lblKKalan), 2, 0);
            tablo.Controls.Add(Kart("Bekleyen talep", out lblKTalep), 3, 0);
            Controls.Add(tablo);

            dgvProjeler.Top += yuk + 10;
            dgvProjeler.Height -= yuk + 10;
        }

        private Panel Kart(string ad, out Label deger)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Yuzey, Margin = new Padding(0, 0, 12, 0), Padding = new Padding(10) };
            deger = new Label { Dock = DockStyle.Top, Height = 40, Text = "0", ForeColor = Tema.Altin, Font = new Font("Segoe UI", 18F, FontStyle.Bold) };
            var etiket = new Label { Dock = DockStyle.Top, Height = 22, Text = ad, ForeColor = Tema.Soluk };
            p.Controls.Add(etiket);
            p.Controls.Add(deger);
            return p;
        }

        private static double Say(string sql)
        {
            return Convert.ToDouble(Veriler.Getir(sql, new SQLiteParameter("@k", CurrentUser.Id)).Rows[0][0]);
        }

        private void KartlariDoldur()
        {
            double odenen = Say("SELECT IFNULL(SUM(o.Tutar), 0) FROM Odemeler o JOIN Musteriler m ON o.MusteriId = m.Id WHERE m.KullaniciId = @k");
            double butce = Say("SELECT IFNULL(SUM(p.Butce), 0) FROM Projeler p JOIN Musteriler m ON p.MusteriId = m.Id WHERE m.KullaniciId = @k AND p.Durum = 'Onaylandı'");

            lblKProje.Text = Say("SELECT COUNT(*) FROM Projeler p JOIN Musteriler m ON p.MusteriId = m.Id WHERE m.KullaniciId = @k").ToString("N0");
            lblKOdenen.Text = odenen.ToString("N0");
            lblKKalan.Text = Math.Max(0, butce - odenen).ToString("N0");
            lblKTalep.Text = Say("SELECT COUNT(*) FROM Talepler t JOIN Musteriler m ON t.MusteriId = m.Id WHERE m.KullaniciId = @k AND t.Durum = 'Beklemede'").ToString("N0");
        }
    }
}
