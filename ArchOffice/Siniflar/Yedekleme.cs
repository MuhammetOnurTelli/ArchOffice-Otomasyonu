using System;
using System.IO;
using System.Windows.Forms;

namespace ArchOffice
{
    // Veritabanını, proje dosyalarını ve logoyu seçilen klasöre kopyalar.
    public static class Yedekleme
    {
        public static void YedekAl()
        {
            using (var sec = new FolderBrowserDialog())
            {
                sec.Description = "Yedeğin kaydedileceği klasörü seçin";
                if (sec.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string kaynak = Application.StartupPath;
                    string hedef = Path.Combine(sec.SelectedPath,
                        "ArchOffice_Yedek_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                    Directory.CreateDirectory(hedef);

                    File.Copy(Path.Combine(kaynak, "archoffice.db"), Path.Combine(hedef, "archoffice.db"));

                    foreach (string logo in Directory.GetFiles(kaynak, "logo_*"))
                        File.Copy(logo, Path.Combine(hedef, Path.GetFileName(logo)));

                    string dosyalar = Path.Combine(kaynak, "Dosyalar");
                    if (Directory.Exists(dosyalar))
                    {
                        foreach (string dosya in Directory.GetFiles(dosyalar, "*", SearchOption.AllDirectories))
                        {
                            string yeni = Path.Combine(hedef, dosya.Substring(kaynak.TrimEnd('\\').Length + 1));
                            Directory.CreateDirectory(Path.GetDirectoryName(yeni));
                            File.Copy(dosya, yeni);
                        }
                    }

                    Bildirim.Goster("Yedek alındı:\n" + hedef);
                }
                catch (Exception ex)
                {
                    Bildirim.Goster("Yedek alınamadı: " + ex.Message);
                }
            }
        }
    }
}
