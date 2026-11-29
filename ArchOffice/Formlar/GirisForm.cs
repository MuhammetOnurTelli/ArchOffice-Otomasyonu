using System;
using System.Data.SQLite;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
            Duzenle();
        }
        private void Duzenle()
        {
            int x = 250, w = 300;

            Controls.Add(new Label
            {
                Text = "ARCHOFFICE",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Tema.Altin,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 50, 800, 60)
            });
            Controls.Add(new Label
            {
                Text = "Mimarlık Ofisi Yönetim Sistemi",
                ForeColor = Tema.Soluk,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(0, 110, 800, 25)
            });

            lblKullanici.Location = new Point(x, 160);
            txtKullaniciAdi.Font = new Font("Segoe UI", 12F);
            txtKullaniciAdi.SetBounds(x, 185, w, 30);

            lblSifre.Location = new Point(x, 235);
            txtSifre.Font = new Font("Segoe UI", 12F);
            txtSifre.SetBounds(x, 260, w, 30);

            btnGiris.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGiris.SetBounds(x, 315, w, 40);

            btnUyeOl.BackColor = Tema.Zemin;
            btnUyeOl.ForeColor = Tema.Altin;
            btnUyeOl.FlatAppearance.BorderSize = 1;
            btnUyeOl.FlatAppearance.BorderColor = Tema.Altin;
            btnUyeOl.SetBounds(x, 365, w, 36);

            lblHata.AutoSize = false;
            lblHata.TextAlign = ContentAlignment.MiddleCenter;
            lblHata.SetBounds(0, 410, 800, 24);
            var btnSifre = new Button
            {
                Text = "Şifre Değiştir",
                FlatStyle = FlatStyle.Flat,
                BackColor = Tema.Zemin,
                ForeColor = Tema.Altin,
                Cursor = Cursors.Hand,
                Bounds = new Rectangle(x, lblHata.Bottom + 6, w, btnUyeOl.Height)
            };
            btnSifre.FlatAppearance.BorderColor = Tema.Altin;
            btnSifre.Click += (s, e) => new SifreForm().ShowDialog();
            Controls.Add(btnSifre);
            ClientSize = new Size(ClientSize.Width, Math.Max(ClientSize.Height, btnSifre.Bottom + 16));
            AcceptButton = btnGiris;
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullanici = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullanici == "" || sifre == "")
            {
                lblHata.Text = "Kullanıcı adı ve şifre boş olamaz.";
                return;
            }

            var tablo = Veriler.Getir(
                "SELECT Id, Rol, AdSoyad FROM Kullanicilar WHERE KullaniciAdi = @k AND SifreHash = @s AND Aktif = 1",
                new SQLiteParameter("@k", kullanici),
                new SQLiteParameter("@s", Sifreleme.Hashle(sifre)));

            if (tablo.Rows.Count == 0)
            {
                lblHata.Text = "Kullanıcı adı veya şifre hatalı.";
                return;
            }

            lblHata.Text = "";
            string rol = tablo.Rows[0]["Rol"].ToString();
            CurrentUser.Id = Convert.ToInt32(tablo.Rows[0]["Id"]);
            CurrentUser.KullaniciAdi = kullanici;
            CurrentUser.AdSoyad = tablo.Rows[0]["AdSoyad"].ToString();
            CurrentUser.Rol = rol;
            IslemGecmisi.Kaydet("Giriş", rol);
            if (rol == "Yönetici")
            {
                txtSifre.Text = "";
                Hide();
                new DashboardForm().ShowDialog();
                Show();
            }
            else
            {
                                if (rol == "Müşteri")
                {
                    txtSifre.Text = "";
                    Hide();
                    new MusteriForm().ShowDialog();
                    Show();
                }
                else if (rol == "Mimar")
                {
                    txtSifre.Text = "";
                    Hide();
                    new MimarForm().ShowDialog();
                    Show();
                }
                else
                {
                    Bildirim.Goster("Hoş geldiniz, " + CurrentUser.AdSoyad + " (" + rol + ")");
                }
            }
            
        }

        private void btnUyeOl_Click(object sender, EventArgs e)
        {
            new UyeOlForm().ShowDialog();
        }
    }
}
