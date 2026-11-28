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
        [DllImport("user32.dll")]
        private static extern IntPtr GetParent(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int index);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int index, int value);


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
                    cb.DrawMode = DrawMode.OwnerDrawFixed;
                    cb.ItemHeight = 20;
                    cb.DrawItem += (s, e) =>
                    {
                        if (e.Index < 0) return;
                        bool secili = (e.State & DrawItemState.Selected) != 0;
                        using (var f = new SolidBrush(secili ? Altin : Yuzey))
                            e.Graphics.FillRectangle(f, e.Bounds);
                        TextRenderer.DrawText(e.Graphics, cb.GetItemText(cb.Items[e.Index]), cb.Font,
                            e.Bounds, secili ? Zemin : Yazi, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                    };
                    new KutuBoya(cb);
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
                    new TarihBoya(dt);
                    dt.DropDown += (s, e) =>
                    {
                        IntPtr takvim = SendMessage(dt.Handle, 0x1008, IntPtr.Zero, IntPtr.Zero);

                        if (takvim != IntPtr.Zero)
                        {
                            SetWindowTheme(takvim, "", "");
                            IntPtr kap = GetParent(takvim);
                            if (kap != IntPtr.Zero)
                            {
                                SetWindowLong(kap, -16, GetWindowLong(kap, -16) & ~0x00800000); // WS_BORDER kaldır
                                SetWindowLong(kap, -20, GetWindowLong(kap, -20) & ~0x00020000 & ~0x00000200); // kenar stilleri kaldır
                            }
                        }
                    };
                }
                else if (c is GroupBox || c is CheckBox || c is RadioButton)
                {
                    c.ForeColor = Yazi;
                }
                Boya(c);
            }

        }
        private class KutuBoya : NativeWindow
        {
            private readonly ComboBox k;

            public KutuBoya(ComboBox k)
            {
                this.k = k;
                if (k.IsHandleCreated) AssignHandle(k.Handle);
                k.HandleCreated += (s, e) => AssignHandle(k.Handle);
                k.HandleDestroyed += (s, e) => ReleaseHandle();
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != 0x000F && m.Msg != 0x0085) return; // WM_PAINT, WM_NCPAINT

                using (Graphics g = Graphics.FromHwnd(k.Handle))
                {
                    Rectangle r = k.ClientRectangle;
                    using (var f = new SolidBrush(Yuzey)) g.FillRectangle(f, r);
                    using (var p = new Pen(Altin)) g.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);
                    TextRenderer.DrawText(g, k.Text, k.Font,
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
                if (m.Msg == 0x0201 || m.Msg == 0x0203) { Ac(); return; }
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
            private ToolStripDropDown acilir;

            private void Ac()
            {
                var mc = new MonthCalendar
                {
                    MaxSelectionCount = 1,
                    BackColor = Yuzey,
                    ForeColor = Yazi,
                    TitleBackColor = Altin,
                    TitleForeColor = Zemin,
                    TrailingForeColor = Soluk,
                    ShowToday = false,
                    ShowTodayCircle = false
                };
                mc.HandleCreated += (s, e) => SetWindowTheme(mc.Handle, "", "");
                mc.SetDate(d.Value);

                Size tek = mc.SingleMonthSize;
                var f = new Form
                {
                    FormBorderStyle = FormBorderStyle.None,
                    StartPosition = FormStartPosition.Manual,
                    ShowInTaskbar = false,
                    BackColor = Altin,
                    Padding = new Padding(1),
                    Size = new Size(tek.Width - 4, tek.Height - 10),
                    Location = d.PointToScreen(new Point(0, d.Height))
                };
                var ic = new Panel { Dock = DockStyle.Fill, BackColor = Yuzey };
                mc.Location = new Point(-2, -6);
                ic.Controls.Add(mc);
                f.Controls.Add(ic);

                mc.DateSelected += (s, e) => { d.Value = mc.SelectionStart; f.Close(); };
                f.Deactivate += (s, e) => f.Close();
                var ust = new Panel { Height = 3, Dock = DockStyle.Top, BackColor = Altin };
                f.Controls.Add(ust);
                ust.BringToFront();
                f.Show(d.FindForm());
            }

            private class KoyuCizgi : ToolStripProfessionalRenderer
            {
                protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
                {
                    e.Graphics.Clear(Yuzey);
                }
                protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
                {
                    using (var k = new Pen(Altin))
                        e.Graphics.DrawRectangle(k, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
                }
            }
        }
    }
}