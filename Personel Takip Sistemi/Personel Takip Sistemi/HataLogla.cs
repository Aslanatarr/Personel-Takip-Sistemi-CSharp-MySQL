using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personel_Takip_Sistemi_Resül_Can_Baran_2025
{
    public class HataLogla
    {
        public void Hatalogla(string Hata, int Rapor)
        {
            try
            {

                // Ana klasör: Hata Raporu
                string anaKlasor = Path.Combine(Directory.GetCurrentDirectory(), "Hata Raporu");
                if (!Directory.Exists(anaKlasor))
                {
                    Directory.CreateDirectory(anaKlasor);
                }
                string tarih = DateTime.Now.ToString("yyyy-MM-dd");
                string tarihKlasoru = Path.Combine(anaKlasor, tarih);
                if (!Directory.Exists(tarihKlasoru))
                {
                    Directory.CreateDirectory(tarihKlasoru);
                }
                string dosyaAdi = DateTime.Now.ToString("HH-mm-ss") + ".txt";
                string dosyaYolu = Path.Combine(tarihKlasoru, dosyaAdi);
                File.WriteAllText(dosyaYolu, Hata);
                if (Rapor == 1)
                { MessageBox.Show("Program Hatası Yakalandı : \n \n " + dosyaYolu.ToString() + "\n \n  'Bu konuma Gelerek Kolaylıkla Hatayı Öğrenebilirsiniz", "Hata Raporlama", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                else if (Rapor == 0) {

                }
            }
            catch { }

        }
    }
}
