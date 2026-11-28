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
    public partial class MimarForm : Form
    {
        public MimarForm()
        {
            InitializeComponent();
            var btnDosyalar = new Button
            {
                Text = "Dosyalar",
                Size = btnTalepler.Size,
                Location = new Point(btnTalepler.Right + (btnTalepler.Left - btnTeklif.Right), btnTalepler.Top),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnDosyalar.Click += (s, e) =>
            {
                if (dgvProjeler.CurrentRow == null) { Bildirim.Goster("Önce bir proje seçin."); return; }
                new DosyaForm(Convert.ToInt32(dgvProjeler.CurrentRow.Cells["Id"].Value)).ShowDialog();
            };
            Controls.Add(btnDosyalar);
            Arama.Ekle(dgvProjeler);
            Shown += (s, e) =>
            {
                var dt = Veriler.Getir(
                    @"SELECT g.Baslik, p.Ad, g.SonTarih, g.SonTarih < date('now','localtime') AS Gecikti
          FROM Gorevler g JOIN Projeler p ON p.Id = g.ProjeId
          WHERE p.MimarId = @m AND g.Durum <> 'Tamamlandı'
            AND g.SonTarih <= date('now','localtime','+7 day')
          ORDER BY g.SonTarih",
                    new SQLiteParameter("@m", CurrentUser.Id));
                if (dt.Rows.Count == 0) return;

                string mesaj = "";
                foreach (DataRow r in dt.Rows)
                    mesaj += (Convert.ToInt32(r["Gecikti"]) == 1 ? "GECİKTİ: " : "Yaklaşıyor: ")
                           + r["Baslik"] + " (" + r["Ad"] + ", " + r["SonTarih"] + ")\n";
                Bildirim.Goster(mesaj, "Görev Hatırlatması");
            };
            Tema.Uygula(this);

            lblHosgeldin.Font = Tema.Baslik;
            lblHosgeldin.ForeColor = Tema.Altin;

            dgvProjeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            foreach (Control c in new Control[] { btnYenile, btnCikis, btnAsamalar, btnGorevler, btnTeklif, btnTalepler })
                
            c.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            KartlariEkle();
        }


        private void MimarForm_Load(object sender, EventArgs e)
        {
            lblHosgeldin.Text = "Hoş geldiniz, " + CurrentUser.AdSoyad;
            ProjeleriYukle();
        }
        private void ProjeleriYukle()
        {
            dgvProjeler.DataSource = Veriler.Getir(
                @"SELECT p.Id, p.Ad, u.AdSoyad AS Musteri, p.Tur,
                 p.Alan_m2, p.Butce, p.Durum
          FROM Projeler p
          JOIN Musteriler m ON p.MusteriId = m.Id
          JOIN Kullanicilar u ON m.KullaniciId = u.Id
          WHERE p.MimarId = @mimar
          ORDER BY p.Id DESC",
                new SQLiteParameter("@mimar", CurrentUser.Id));
            KartlariDoldur();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            ProjeleriYukle();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvProjeler.CurrentRow == null)
            {
                Bildirim.Goster("Önce bir proje seçin.");
                return;
            }

            int projeId = Convert.ToInt32(dgvProjeler.CurrentRow.Cells["Id"].Value);
            new AsamaForm(projeId).ShowDialog();
        }

        private void btnGorevler_Click(object sender, EventArgs e)
        {
            if (dgvProjeler.CurrentRow == null)
            {
                Bildirim.Goster("Önce bir proje seçin.");
                return;
            }

            int projeId = Convert.ToInt32(dgvProjeler.CurrentRow.Cells["Id"].Value);
            new GorevForm(projeId).ShowDialog();
        }

        private void btnTeklif_Click(object sender, EventArgs e)
        {
            if (dgvProjeler.CurrentRow == null)
            {
                Bildirim.Goster("Önce bir proje seçin.");
                return;
            }

            int projeId = Convert.ToInt32(dgvProjeler.CurrentRow.Cells["Id"].Value);
            new TeklifForm(projeId).ShowDialog();
        }

        private void btnTalepler_Click(object sender, EventArgs e)
        {
            new TalepListeForm().ShowDialog();
        }

        private void dgvProjeler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private Label lblKAktif, lblKAcik, lblKGeciken, lblKTalep;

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
            tablo.Controls.Add(Kart("Aktif projelerim", out lblKAktif), 0, 0);
            tablo.Controls.Add(Kart("Açık görev", out lblKAcik), 1, 0);
            tablo.Controls.Add(Kart("Geciken görev", out lblKGeciken), 2, 0);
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

        private static string Say(string sql)
        {
            return Convert.ToInt32(Veriler.Getir(sql, new SQLiteParameter("@m", CurrentUser.Id)).Rows[0][0]).ToString();
        }

        private void KartlariDoldur()
        {
            lblKAktif.Text = Say("SELECT COUNT(*) FROM Projeler WHERE MimarId = @m AND Durum = 'Onaylandı'");
            lblKAcik.Text = Say("SELECT COUNT(*) FROM Gorevler g JOIN Projeler p ON p.Id = g.ProjeId WHERE p.MimarId = @m AND g.Durum <> 'Tamamlandı'");
            lblKGeciken.Text = Say("SELECT COUNT(*) FROM Gorevler g JOIN Projeler p ON p.Id = g.ProjeId WHERE p.MimarId = @m AND g.Durum <> 'Tamamlandı' AND g.SonTarih < date('now','localtime')");
            lblKTalep.Text = Say("SELECT COUNT(*) FROM Talepler t JOIN Projeler p ON p.Id = t.ProjeId WHERE p.MimarId = @m AND t.Durum = 'Beklemede'");
        }
    }
}
