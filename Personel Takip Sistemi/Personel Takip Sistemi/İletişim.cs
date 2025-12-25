using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Personel_Takip_Sistemi_Resül_Can_Baran_2025
{
    public partial class İletişim : Form
    {
        public İletişim()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void İletişim_Load(object sender, EventArgs e)
        {
            // 1) ComboBox’taki tüm öğeleri temizle
            guna2ComboBox1.Items.Clear();

            // 2) İstediğin e‑postaları ekle
            guna2ComboBox1.Items.Add("resulalt.249@gmail.com");
            guna2ComboBox1.Items.Add("Baran@gmail.com");   // 1. ek Gmail
            guna2ComboBox1.Items.Add("Can@gmail.com");   // 2. ek Gmail

            // Varsayılan olarak ilk adres seçili olsun (isteğe bağlı)
            if (guna2ComboBox1.Items.Count > 0)
                guna2ComboBox1.SelectedIndex = 0;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            // ComboBox’ta seçili bir öğe var mı?
            if (guna2ComboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir e‑posta adresi seçin.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mailTo = guna2ComboBox1.SelectedItem.ToString();

            // mailto: protokolü ile varsayılan e‑posta istemcisini aç
            string mailtoUrl = $"mailto:{mailTo}";

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = mailtoUrl,
                    UseShellExecute = true   // Windows’un varsayılan uygulamayı açması için
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"E‑posta istemcisi açılamadı:\n{ex.Message}",
                                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
