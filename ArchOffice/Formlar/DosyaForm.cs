using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ArchOffice.Formlar
{
    public class DosyaForm : Form
    {
        private readonly int projeId;
        private readonly DataGridView dgv;

        public DosyaForm(int projeId)
        {
            this.projeId = projeId;

            Text = "ArchOffice - Proje Dosyaları";
            ClientSize = new Size(800, 450);
            MinimumSize = new Size(600, 350);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(16);

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false };
            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ac(); };

            var alt = new Panel { Dock = DockStyle.Bottom, Height = 56 };
            var btnEkle = new Button { Text = "Dosya Ekle", Size = new Size(150, 40), Location = new Point(0, 12) };
            var btnAc = new Button { Text = "Aç", Size = new Size(150, 40), Location = new Point(162, 12) };
            var btnSil = new Button { Text = "Sil", Size = new Size(150, 40), Location = new Point(324, 12) };
            var btnKapat = new Button { Text = "Kapat", Size = new Size(150, 40), Location = new Point(486, 12) };
            btnEkle.Click += (s, e) => Ekle();
            btnAc.Click += (s, e) => Ac();
            btnSil.Click += (s, e) => Sil();
            btnKapat.Click += (s, e) => Close();
            alt.Controls.AddRange(new Control[] { btnEkle, btnAc, btnSil, btnKapat });

            Controls.Add(dgv);
            Controls.Add(alt);

            Tema.Uygula(this);
            Load += (s, e) => Doldur();
        }

        private void Doldur()
        {
            dgv.DataSource = DosyaDeposu.Listele(projeId);
            dgv.Columns["Id"].Visible = false;
            dgv.Columns["KayitYolu"].Visible = false;
        }

        private void Ekle()
        {
            using (var sec = new OpenFileDialog())
            {
                sec.Filter = "Proje dosyaları|*.dwg;*.dxf;*.pdf;*.jpg;*.jpeg;*.png|Tüm dosyalar|*.*";
                if (sec.ShowDialog() != DialogResult.OK) return;

                try
                {
                    int surum = DosyaDeposu.Ekle(projeId, sec.FileName);
                    Doldur();
                    Bildirim.Goster("Dosya eklendi (sürüm " + surum + ").");
                }
                catch (Exception ex)
                {
                    Bildirim.Goster("Dosya eklenemedi: " + ex.Message);
                }
            }
        }
        private void Sil()
        {
            if (dgv.CurrentRow == null)
            {
                Bildirim.Goster("Önce bir dosya seçin.");
                return;
            }

            string ad = dgv.CurrentRow.Cells["DosyaAdi"].Value + " (sürüm " + dgv.CurrentRow.Cells["Surum"].Value + ")";
            if (!Bildirim.Onayla(ad + " silinecek. Bu işlem geri alınamaz. Emin misiniz?")) return;

            try
            {
                DosyaDeposu.Sil(Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value),
                    dgv.CurrentRow.Cells["KayitYolu"].Value.ToString());
                Doldur();
                IslemGecmisi.Kaydet("Dosya silindi", ad);
                Bildirim.Goster("Dosya silindi.");
            }
            catch (Exception ex)
            {
                Bildirim.Goster("Dosya silinemedi (başka programda açık olabilir): " + ex.Message);
            }
        }

        private void Ac()
        {
            if (dgv.CurrentRow == null)
            {
                Bildirim.Goster("Önce bir dosya seçin.");
                return;
            }

            string yol = DosyaDeposu.TamYol(dgv.CurrentRow.Cells["KayitYolu"].Value.ToString());
            if (!File.Exists(yol))
            {
                Bildirim.Goster("Dosya bulunamadı: " + yol);
                return;
            }

            try
            {
                Process.Start(yol);
            }
            catch (Exception ex)
            {
                Bildirim.Goster("Dosya açılamadı: " + ex.Message);
            }
        }
    }
}
