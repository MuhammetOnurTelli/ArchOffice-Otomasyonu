using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ArchOffice
{
    // Tablonun sağ üstüne arama kutusu ekler. Tabloda Durum sütunu varsa durum seçici de ekler.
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

            var durum = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                Width = 150,
                BackColor = Tema.Yuzey,
                ForeColor = Tema.Yazi,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Visible = false
            };
            durum.Location = new Point(etiket.Left - durum.Width - 16, kutu.Top);

            var gecici = new Panel();
            gecici.Controls.Add(durum);
            Tema.Boya(gecici);
            ana.Controls.Add(durum); ana.Controls.Add(etiket);
            ana.Controls.Add(kutu);

            kutu.TextChanged += (s, e) => Suz(dgv, kutu.Text, durum);
            durum.SelectedIndexChanged += (s, e) => Suz(dgv, kutu.Text, durum);
            dgv.DataSourceChanged += (s, e) =>
            {
                DurumlariDoldur(dgv, durum);
                Suz(dgv, kutu.Text, durum);
            };
            DurumlariDoldur(dgv, durum);
        }

        private static void DurumlariDoldur(DataGridView dgv, ComboBox durum)
        {
            var tablo = dgv.DataSource as DataTable;
            bool var = tablo != null && tablo.Columns.Contains("Durum");
            durum.Visible = var;
            if (!var) return;

            string onceki = durum.Text;
            durum.Items.Clear();
            durum.Items.Add("Tüm durumlar");
            var liste = new List<string>();
            foreach (DataRow r in tablo.Rows)
            {
                string d = r["Durum"].ToString();
                if (d != "" && !liste.Contains(d)) liste.Add(d);
            }
            liste.Sort();
            durum.Items.AddRange(liste.ToArray());
            int i = durum.Items.IndexOf(onceki);
            durum.SelectedIndex = i < 0 ? 0 : i;
        }

        private static void Suz(DataGridView dgv, string metin, ComboBox durum)
        {
            var tablo = dgv.DataSource as DataTable;
            if (tablo == null) return;

            var sartlar = new List<string>();
            if (tablo.Columns.Contains("Durum") && durum.SelectedIndex > 0)
                sartlar.Add("[Durum] = '" + durum.Text.Replace("'", "''") + "'");

            if (metin.Trim() != "")
            {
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
                sartlar.Add("(" + string.Join(" OR ", kosullar) + ")");
            }

            tablo.DefaultView.RowFilter = string.Join(" AND ", sartlar);
        }
    }
}