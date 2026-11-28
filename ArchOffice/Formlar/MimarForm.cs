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
    }
}
