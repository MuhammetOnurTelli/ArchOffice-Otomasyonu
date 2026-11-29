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
    public partial class YoneticiForm : Form
    {
        public YoneticiForm()
        {
            InitializeComponent();
            btnRapolar.Text = "Raporlar";
            SifreButonuEkle();
            Tema.Uygula(this);
            Duzenle();
            Arama.Ekle(dgvKullanicilar);
        }
        private Button btnSifirla;

        private void SifreButonuEkle()
        {
            btnSifirla = new Button { Text = "Şifre Sıfırla" };
            btnSifirla.Click += btnSifirla_Click;
            Controls.Add(btnSifirla);
        }
        private void Duzenle()
        {
            ClientSize = new Size(1000, 600);
            MinimumSize = new Size(800, 500);

            lblBaslik.Location = new Point(16, 14);

            dgvKullanicilar.Location = new Point(16, 50);
            dgvKullanicilar.Size = new Size(ClientSize.Width - 32, ClientSize.Height - 50 - 80);
            dgvKullanicilar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            Button[] butonlar = { btnYenile, btnAktifPasif, btnSifirla, btnRapolar, btnTalepler, btnProjeler }; ;
            int x = 16;
            int y = ClientSize.Height - 60;
            foreach (Button b in butonlar)

            {
                b.Size = new Size(170, 40);
                b.Location = new Point(x, y);
                b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                x += 170 + 12;
            }
        }
        private void YoneticiForm_Load(object sender, EventArgs e)
        {
            dgvKullanicilar.DataSource = Veriler.Getir("SELECT Id, KullaniciAdi, AdSoyad, Rol, Telefon, Email, Aktif FROM Kullanicilar");
        }

        private void btnAktifPasif_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                Bildirim.Goster("Önce tablodan bir kullanıcı seçin.");
                return;
            }

            var satir = dgvKullanicilar.CurrentRow;
            if (satir.Cells["Rol"].Value.ToString() == "Yönetici")
            {
                Bildirim.Goster("Yönetici hesabı pasif yapılamaz.");
                return;
            }

            int yeniDurum = Convert.ToInt32(satir.Cells["Aktif"].Value) == 1 ? 0 : 1;
            Veriler.Calistir("UPDATE Kullanicilar SET Aktif = @a WHERE Id = @id",
                new SQLiteParameter("@a", yeniDurum),
                new SQLiteParameter("@id", Convert.ToInt32(satir.Cells["Id"].Value)));

            dgvKullanicilar.DataSource = Veriler.Getir("SELECT Id, KullaniciAdi, AdSoyad, Rol, Telefon, Email, Aktif FROM Kullanicilar");
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            dgvKullanicilar.DataSource = Veriler.Getir("SELECT Id, KullaniciAdi, AdSoyad, Rol, Telefon, Email, Aktif FROM Kullanicilar");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new YoneticiProjeForm().ShowDialog();
        }

        private void btnRapolar_Click(object sender, EventArgs e)
        {
            new RaporForm().ShowDialog();
        }

        private void btnTalepler_Click(object sender, EventArgs e)
        {
            new TalepListeForm().ShowDialog();
        }
        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                Bildirim.Goster("Önce tablodan bir kullanıcı seçin.");
                return;
            }

            var satir = dgvKullanicilar.CurrentRow;
            string ad = satir.Cells["KullaniciAdi"].Value.ToString();
            if (!Bildirim.Onayla(ad + " için geçici şifre oluşturulacak. Devam edilsin mi?")) return;

            string gecici = "Gecici" + new Random().Next(1000, 10000);
            Veriler.Calistir("UPDATE Kullanicilar SET SifreHash = @s WHERE Id = @id",
                new SQLiteParameter("@s", Sifreleme.Hashle(gecici)),
                new SQLiteParameter("@id", Convert.ToInt32(satir.Cells["Id"].Value)));
            IslemGecmisi.Kaydet("Şifre sıfırlandı", ad);

            Bildirim.Goster(ad + " için geçici şifre: " + gecici + "\nKullanıcıya iletin, girişten sonra değiştirmesini söyleyin.");
        }
    }
}
