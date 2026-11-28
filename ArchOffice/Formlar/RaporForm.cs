using System;
using System.Windows.Forms.DataVisualization.Charting;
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
    public partial class RaporForm : Form
    {
        public RaporForm()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void RaporForm_Load(object sender, EventArgs e)
        {
            lblToplamProje.Text = Veriler.Getir("SELECT COUNT(*) AS S FROM Projeler").Rows[0]["S"].ToString();
            lblBekleyen.Text = Veriler.Getir("SELECT COUNT(*) AS S FROM Projeler WHERE Durum = 'Onay Bekliyor'").Rows[0]["S"].ToString();

            object butce = Veriler.Getir("SELECT SUM(Butce) AS T FROM Projeler").Rows[0]["T"];
            lblButce.Text = (butce == DBNull.Value ? 0m : Convert.ToDecimal(butce)).ToString("N0") + " TL";

            object odeme = Veriler.Getir("SELECT SUM(Tutar) AS T FROM Odemeler").Rows[0]["T"];
            lblOdeme.Text = (odeme == DBNull.Value ? 0m : Convert.ToDecimal(odeme)).ToString("N0") + " TL";
            ClientSize = new Size(860, 600);
            var grafik = new Chart { Location = new Point(420, 20), Size = new Size(420, 280), BackColor = Tema.Yuzey };
            var alan = new ChartArea { BackColor = Tema.Yuzey };
            grafik.ChartAreas.Add(alan);
            grafik.Legends.Add(new Legend { BackColor = Tema.Yuzey, ForeColor = Tema.Yazi });
            grafik.Titles.Add(new Title("Duruma göre projeler", Docking.Top, new Font("Segoe UI", 11F), Tema.Altin));
            var seri = new Series { ChartType = SeriesChartType.Pie, IsValueShownAsLabel = true, LabelForeColor = Tema.Yazi };
            foreach (DataRow r in Veriler.Getir("SELECT Durum, COUNT(*) AS S FROM Projeler GROUP BY Durum").Rows)
                seri.Points.AddXY(r["Durum"].ToString(), Convert.ToInt32(r["S"]));
            grafik.Series.Add(seri);
            Controls.Add(grafik);
            var grafik2 = new Chart { Location = new Point(30, btnKapat.Bottom + 15), Size = new Size(810, 260), BackColor = Tema.Yuzey };
            var alan2 = new ChartArea { BackColor = Tema.Yuzey };
            alan2.AxisX.LabelStyle.ForeColor = Tema.Yazi;
            alan2.AxisY.LabelStyle.ForeColor = Tema.Yazi;
            alan2.AxisX.LineColor = Tema.Yazi;
            alan2.AxisY.LineColor = Tema.Yazi;
            alan2.AxisX.MajorGrid.Enabled = false;
            alan2.AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);
            grafik2.ChartAreas.Add(alan2);
            grafik2.Titles.Add(new Title("Aylık toplam ödeme (TL)", Docking.Top, new Font("Segoe UI", 11F), Tema.Altin));
            var seri2 = new Series { ChartType = SeriesChartType.Column, Color = Tema.Altin, IsValueShownAsLabel = true, LabelForeColor = Tema.Yazi, LabelFormat = "N0" };
            foreach (DataRow r in Veriler.Getir("SELECT substr(Tarih, 1, 7) AS Ay, SUM(Tutar) AS T FROM Odemeler WHERE Tarih IS NOT NULL GROUP BY Ay ORDER BY Ay").Rows)
                seri2.Points.AddXY(r["Ay"].ToString(), Convert.ToDouble(r["T"]));
            grafik2.Series.Add(seri2);
            Controls.Add(grafik2);
            btnKapat.BringToFront();
            ClientSize = new Size(860, grafik2.Bottom + 20);
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnKapat_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
