using System.Drawing;
using System.Windows.Forms;

namespace ArchOffice
{
    // Temaya uygun bilgi penceresi.
    public static class Bildirim
    {
        public static void Goster(string mesaj, string baslik = "ArchOffice")
        {
            using (var f = new Form())
            {
                f.Text = baslik;
                f.ClientSize = new Size(520, 260);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.Padding = new Padding(16);

                var alan = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                alan.Controls.Add(new Label { Text = mesaj, AutoSize = true, MaximumSize = new Size(460, 0) });

                var alt = new Panel { Dock = DockStyle.Bottom, Height = 48 };
                var tamam = new Button
                {
                    Text = "Tamam",
                    Size = new Size(120, 36),
                    Dock = DockStyle.Right,
                    DialogResult = DialogResult.OK
                };
                alt.Controls.Add(tamam);

                f.Controls.Add(alan);
                f.Controls.Add(alt);
                f.AcceptButton = tamam;
                f.CancelButton = tamam;

                Tema.Uygula(f);
                f.ShowDialog();
            }
        }
        public static bool Onayla(string mesaj, string baslik = "ArchOffice")
        {
            using (var f = new Form())
            {
                f.Text = baslik;
                f.ClientSize = new Size(520, 200);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.Padding = new Padding(16);

                var alan = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
                alan.Controls.Add(new Label { Text = mesaj, AutoSize = true, MaximumSize = new Size(460, 0) });

                var alt = new Panel { Dock = DockStyle.Bottom, Height = 48 };
                var evet = new Button { Text = "Evet", Size = new Size(120, 36), Dock = DockStyle.Right, DialogResult = DialogResult.Yes };
                var hayir = new Button { Text = "Hayır", Size = new Size(120, 36), Dock = DockStyle.Right, DialogResult = DialogResult.No };
                alt.Controls.Add(evet);
                alt.Controls.Add(hayir);

                f.Controls.Add(alan);
                f.Controls.Add(alt);
                f.AcceptButton = hayir;
                f.CancelButton = hayir;

                Tema.Uygula(f);
                return f.ShowDialog() == DialogResult.Yes;
            }
        }
    }
}
