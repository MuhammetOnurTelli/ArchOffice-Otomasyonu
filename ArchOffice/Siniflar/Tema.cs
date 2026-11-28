using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;

namespace ArchOffice
{
    public static class Tema
    {// F. Antrasit ve Kum (en sakin, kurumsal)
        public static readonly Color Zemin = ColorTranslator.FromHtml("#23262B");
        public static readonly Color Yuzey = ColorTranslator.FromHtml("#2E3238");
        public static readonly Color Altin = ColorTranslator.FromHtml("#B8A088");
        public static readonly Color Yazi = ColorTranslator.FromHtml("#F0EEEA");
        public static readonly Color Soluk = ColorTranslator.FromHtml("#9A9EA5");
        public static readonly Color Hata = ColorTranslator.FromHtml("#E5736B");

        public static void Uygula(Form form)
        {
            form.BackColor = Zemin;
            form.ForeColor = Yazi;
            form.Font = Normal;
            Boya(form);
            BaslikKoyulastir(form);
        }

        public static readonly Font Normal = new Font("Segoe UI", 10F);
        public static readonly Font Baslik = new Font("Segoe UI", 16F, FontStyle.Bold);
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string app, string idList);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr w, IntPtr l);


        private static void BaslikKoyulastir(Form form)
        {
            form.HandleCreated += (s, e) =>
            {
                int koyu = 1;
                DwmSetWindowAttribute(form.Handle, 20, ref koyu, 4);
                int renk = 0x002B2623; // zemin rengi
                DwmSetWindowAttribute(form.Handle, 35, ref renk, 4);

            };
        }

        private static void Boya(Control ana)
        {
            foreach (Control c in ana.Controls)
            {
                if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                    b.BackColor = Altin;
                    b.ForeColor = Zemin;
                    b.Cursor = Cursors.Hand;
                }
                else if (c is Label l)
                {
                    l.ForeColor = l.Name == "lblHata" ? Hata : Yazi;
                }
                else if (c is TextBox t)
                {
                    t.BackColor = Yuzey;
                    t.ForeColor = Yazi;
                    t.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = Yuzey;
                    cb.ForeColor = Yazi;
                    cb.FlatStyle = FlatStyle.Flat;
                }
                else if (c is DataGridView g)
                {
                    g.BackgroundColor = Zemin;
                    g.BorderStyle = BorderStyle.None;
                    g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    g.GridColor = Yuzey;
                    g.EnableHeadersVisualStyles = false;
                    g.RowHeadersVisible = false;
                    g.AllowUserToAddRows = false;
                    g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                    g.ColumnHeadersHeight = 38;
                    g.RowTemplate.Height = 32;
                    g.ColumnHeadersDefaultCellStyle.BackColor = Yuzey;
                    g.ColumnHeadersDefaultCellStyle.ForeColor = Altin;
                    g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Yuzey;
                    g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Altin;
                    g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    g.DefaultCellStyle.BackColor = Zemin;
                    g.DefaultCellStyle.ForeColor = Yazi;
                    g.AlternatingRowsDefaultCellStyle.BackColor = Yuzey;
                    g.DefaultCellStyle.SelectionBackColor = Altin;
                    g.DefaultCellStyle.SelectionForeColor = Zemin;
                }
                else if (c is DateTimePicker dt)
                {
                    dt.CalendarMonthBackground = Yuzey;
                    dt.CalendarForeColor = Yazi;
                    dt.CalendarTitleBackColor = Altin;
                    dt.CalendarTitleForeColor = Zemin;
                    dt.DropDown += (s, e) =>
                    {
                        IntPtr takvim = SendMessage(dt.Handle, 0x1008, IntPtr.Zero, IntPtr.Zero);
                        if (takvim != IntPtr.Zero) SetWindowTheme(takvim, "", "");
                    };
                }
                else if (c is GroupBox || c is CheckBox || c is RadioButton)
                {
                    c.ForeColor = Yazi;
                }
                Boya(c);
            }
        }
        private class TarihBoya : NativeWindow
        {
            private readonly DateTimePicker d;

            public TarihBoya(DateTimePicker d)
            {
                this.d = d;
                if (d.IsHandleCreated) AssignHandle(d.Handle);
                d.HandleCreated += (s, e) => AssignHandle(d.Handle);
                d.HandleDestroyed += (s, e) => ReleaseHandle();
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != 0x000F) return; // WM_PAINT

                using (Graphics g = Graphics.FromHwnd(d.Handle))
                {
                    Rectangle r = d.ClientRectangle;
                    using (var f = new SolidBrush(Yuzey)) g.FillRectangle(f, r);
                    using (var k = new Pen(Altin)) g.DrawRectangle(k, 0, 0, r.Width - 1, r.Height - 1);
                    TextRenderer.DrawText(g, d.Text, d.Font,
                        new Rectangle(4, 0, r.Width - 24, r.Height), Yazi,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                    using (var ok = new Pen(Altin, 2))
                    {
                        int x = r.Width - 12, y = r.Height / 2;
                        g.DrawLines(ok, new[] { new Point(x - 4, y - 2), new Point(x, y + 2), new Point(x + 4, y - 2) });
                    }
                }
            }
        }
    }
}