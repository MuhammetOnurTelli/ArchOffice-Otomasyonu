using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    // Projenin vadeli (beklenen) ödemeleri.
    public class VadeForm : Form
    {
        private readonly int projeId;
        private readonly DataGridView dgv;
        private readonly TextBox txtTutar;
        private readonly DateTimePicker dtpVade;

        public static void TabloHazirla()
        {
            Veriler.Calistir(
                @"CREATE TABLE IF NOT EXISTS OdemeVadeleri (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProjeId INTEGER NOT NULL REFERENCES Projeler(Id),
                    Tutar REAL NOT NULL,
                    VadeTarihi TEXT NOT NULL,
                    Odendi INTEGER NOT NULL DEFAULT 0)");
        }

        public VadeForm(int projeId)
        {
            this.projeId = projeId;
            TabloHazirla();

            Text = "ArchOffice - Ödeme Vadeleri";
            ClientSize = new Size(800, 450);
            MinimumSize = new Size(760, 350);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(16);

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false };

            var alt = new Panel { Dock = DockStyle.Bottom, Height = 90 };
            var lblTutar = new Label { Text = "Tutar (TL):", AutoSize = true, Location = new Point(0, 12) };
            txtTutar = new TextBox { Location = new Point(0, 48), Width = 140 };
            var lblVade = new Label { Text = "Vade tarihi:", AutoSize = true, Location = new Point(156, 12) };
            dtpVade = new DateTimePicker { Location = new Point(156, 48), Width = 140, Format = DateTimePickerFormat.Short };
            var btnEkle = new Button { Text = "Vade Ekle", Size = new Size(130, 36), Location = new Point(312, 44) };
            var btnOdendi = new Button { Text = "Ödendi Yap", Size = new Size(130, 36), Location = new Point(454, 44) };
            var btnKapat = new Button { Text = "Kapat", Size = new Size(130, 36), Location = new Point(596, 44) };
            btnEkle.Click += (s, e) => Ekle();
            btnOdendi.Click += (s, e) => OdendiYap();
            btnKapat.Click += (s, e) => Close();
            alt.Controls.AddRange(new Control[] { lblTutar, txtTutar, lblVade, dtpVade, btnEkle, btnOdendi, btnKapat });

            Controls.Add(dgv);
            Controls.Add(alt);

            Tema.Uygula(this);
            Load += (s, e) => Doldur();
        }

        private void Doldur()
        {
            dgv.DataSource = Veriler.Getir(
                @"SELECT Id, Tutar, VadeTarihi,
                         CASE WHEN Odendi = 1 THEN 'Ödendi'
                              WHEN VadeTarihi < date('now','localtime') THEN 'Gecikti'
                              ELSE 'Bekliyor' END AS Durum
                  FROM OdemeVadeleri
                  WHERE ProjeId = @p
                  ORDER BY VadeTarihi",
                new SQLiteParameter("@p", projeId));
            dgv.Columns["Id"].Visible = false;
        }

        private void Ekle()
        {
            double tutar;
            if (!double.TryParse(txtTutar.Text.Trim(), out tutar) || tutar <= 0)
            {
                Bildirim.Goster("Geçerli bir tutar girin.");
                return;
            }

            Veriler.Calistir(
                "INSERT INTO OdemeVadeleri (ProjeId, Tutar, VadeTarihi) VALUES (@p, @t, @v)",
                new SQLiteParameter("@p", projeId),
                new SQLiteParameter("@t", tutar),
                new SQLiteParameter("@v", dtpVade.Value.ToString("yyyy-MM-dd")));

            txtTutar.Text = "";
            Doldur();
        }

        // Vadeyi kapatır ve Odemeler tablosuna alınan ödeme olarak yazar.
        private void OdendiYap()
        {
            if (dgv.CurrentRow == null)
            {
                Bildirim.Goster("Önce bir vade seçin.");
                return;
            }
            if (dgv.CurrentRow.Cells["Durum"].Value.ToString() == "Ödendi")
            {
                Bildirim.Goster("Bu vade zaten ödenmiş.");
                return;
            }

            Veriler.Calistir(
                @"BEGIN;
                  INSERT INTO Odemeler (ProjeId, MusteriId, Tutar, Tarih, Tur, Aciklama)
                    SELECT v.ProjeId, p.MusteriId, v.Tutar, date('now','localtime'), 'Taksit',
                           'Vade: ' || v.VadeTarihi
                    FROM OdemeVadeleri v JOIN Projeler p ON p.Id = v.ProjeId
                    WHERE v.Id = @id AND v.Odendi = 0;
                  UPDATE OdemeVadeleri SET Odendi = 1 WHERE Id = @id;
                  COMMIT;",
                new SQLiteParameter("@id", Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value)));
            Doldur();
        }
    }
}
