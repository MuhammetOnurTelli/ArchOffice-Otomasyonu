using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ArchOffice
{
    // Tablonun sağ üstüne, tüm sütunlarda arayan bir kutu ekler.
    public static class Arama
    {
        public static void Ekle(DataGridView dgv)
        {
            Control ana = dgv.Parent;
            var kutu = new TextBox
            {
                Width = 300,
                BackColor = Tema.Yuzey,
                ForeColor = Tema.Yazi,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            kutu.Location = new Point(dgv.Right - kutu.Width, (dgv.Top - kutu.Height) / 2);

            var etiket = new Label
            {
                Text = "Ara:",
                AutoSize = true,
                ForeColor = Tema.Yazi,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            etiket.Location = new Point(kutu.Left - 40, kutu.Top + 3);

            ana.Controls.Add(etiket);
            ana.Controls.Add(kutu);

            kutu.TextChanged += (s, e) => Suz(dgv, kutu.Text);
            dgv.DataSourceChanged += (s, e) => Suz(dgv, kutu.Text);
        }

        private static void Suz(DataGridView dgv, string metin)
        {
            var tablo = dgv.DataSource as DataTable;
            if (tablo == null) return;

            if (metin.Trim() == "")
            {
                tablo.DefaultView.RowFilter = "";
                return;
            }

            // Filtrede özel anlamı olan karakterleri etkisizleştir.
            var aranan = new StringBuilder();
            foreach (char c in metin.Trim())
            {
                if (c == '\'') aranan.Append("''");
                else if (c == '[' || c == ']' || c == '*' || c == '%') aranan.Append("[" + c + "]");
                else aranan.Append(c);
            }

            var kosullar = new List<string>();
            foreach (DataColumn sutun in tablo.Columns)
                kosullar.Add("CONVERT([" + sutun.ColumnName + "], 'System.String') LIKE '%" + aranan + "%'");

            tablo.DefaultView.RowFilter = string.Join(" OR ", kosullar);
        }
    }
}
