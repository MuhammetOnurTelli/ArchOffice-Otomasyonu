using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ArchOffice
{
    // Tablodaki görünen satırları (arama/filtre uygulanmış hâliyle) Excel'de açılan CSV dosyasına yazar.
    public static class CsvAktar
    {
        // Tablonun yanına "Excel'e Aktar" butonu ekler.
        public static Button ButonEkle(DataGridView dgv, Point konum, string dosyaAdi)
        {
            var btn = new Button { Text = "Excel'e Aktar", Size = new Size(130, 28), Location = konum };
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btn.Click += (s, e) => Kaydet(dgv, dosyaAdi);
            var gecici = new Panel();
            gecici.Controls.Add(btn);
            Tema.Boya(gecici);
            dgv.Parent.Controls.Add(btn);
            return btn;
        }

        public static void Kaydet(DataGridView dgv, string dosyaAdi)
        {
            if (dgv.Rows.Count == 0)
            {
                Bildirim.Goster("Aktarılacak kayıt yok.");
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV dosyası (*.csv)|*.csv";
                sfd.FileName = dosyaAdi + "_" + DateTime.Now.ToString("yyyy-MM-dd") + ".csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder();
                var sutunlar = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
                sb.AppendLine(string.Join(";", sutunlar.Select(c => Kacir(c.HeaderText))));

                foreach (DataGridViewRow satir in dgv.Rows)
                {
                    if (satir.IsNewRow || !satir.Visible) continue;
                    sb.AppendLine(string.Join(";", sutunlar.Select(c => Kacir(Convert.ToString(satir.Cells[c.Index].Value)))));
                }

                try
                {
                    // BOM'lu UTF-8: Excel Türkçe karakterleri doğru gösterir. Ayraç ';' Türkçe Excel içindir.
                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    Bildirim.Goster("Dosya kaydedildi:\n" + sfd.FileName);
                }
                catch (IOException)
                {
                    Bildirim.Goster("Dosya yazılamadı. Excel'de açıksa kapatıp tekrar deneyin.");
                }
            }
        }

        private static string Kacir(string metin)
        {
            metin = metin ?? "";
            if (metin.Contains(";") || metin.Contains("\"") || metin.Contains("\n"))
                return "\"" + metin.Replace("\"", "\"\"") + "\"";
            return metin;
        }
    }
}
