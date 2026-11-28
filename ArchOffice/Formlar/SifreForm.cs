using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    // Kullanıcı eski şifresini doğrulayıp yeni şifre belirler.
    public class SifreForm : Form
    {
        private readonly TextBox txtKullanici, txtEski, txtYeni, txtTekrar;

        public SifreForm()
        {
            Text = "ArchOffice - Şifre Değiştir";
            ClientSize = new Size(420, 400);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            txtKullanici = Alan("Kullanıcı adı:", 20, false);
            txtEski = Alan("Eski şifre:", 90, true);
            txtYeni = Alan("Yeni şifre:", 160, true);
            txtTekrar = Alan("Yeni şifre (tekrar):", 230, true);

            var btnKaydet = new Button { Text = "Kaydet", Size = new Size(140, 40), Location = new Point(24, 324) };
            var btnKapat = new Button { Text = "Kapat", Size = new Size(140, 40), Location = new Point(256, 324) };
            btnKaydet.Click += (s, e) => Kaydet();
            btnKapat.Click += (s, e) => Close();
            Controls.Add(btnKaydet);
            Controls.Add(btnKapat);
            AcceptButton = btnKaydet;

            Tema.Uygula(this);
        }

        private TextBox Alan(string etiket, int y, bool gizli)
        {
            Controls.Add(new Label { Text = etiket, AutoSize = true, Location = new Point(24, y) });
            var kutu = new TextBox
            {
                Location = new Point(24, y + 28),
                Width = 372,
                UseSystemPasswordChar = gizli
            };
            Controls.Add(kutu);
            return kutu;
        }

        private void Kaydet()
        {
            if (txtYeni.Text.Length < 6)
            {
                Bildirim.Goster("Yeni şifre en az 6 karakter olmalı.");
                return;
            }
            if (txtYeni.Text != txtTekrar.Text)
            {
                Bildirim.Goster("Yeni şifreler aynı değil.");
                return;
            }

            // Kullanıcı adı ve eski şifre yanlışsa hiçbir satır değişmez.
            int sayi = Veriler.Calistir(
                "UPDATE Kullanicilar SET SifreHash = @yeni WHERE KullaniciAdi = @k AND SifreHash = @eski AND Aktif = 1",
                new SQLiteParameter("@yeni", Sifreleme.Hashle(txtYeni.Text)),
                new SQLiteParameter("@k", txtKullanici.Text.Trim()),
                new SQLiteParameter("@eski", Sifreleme.Hashle(txtEski.Text)));

            if (sayi == 0)
            {
                Bildirim.Goster("Kullanıcı adı veya eski şifre hatalı.");
                return;
            }

            Bildirim.Goster("Şifreniz değiştirildi.");
            Close();
        }
    }
}
