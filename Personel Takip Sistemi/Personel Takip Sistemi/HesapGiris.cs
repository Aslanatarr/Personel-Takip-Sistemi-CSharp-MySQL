using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Personel_Takip_Sistemi_Resül_Can_Baran_2025
{
    public partial class HesapGiris : Form
    {
        HataLogla Hata = new HataLogla();
        private Bitmap backgroundBitmap;
        public HesapGiris()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += HesapGiris_KeyDown;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.Paint += HesapGiris_Paint;
            FormunTasarımı();
        }
        private void HesapGiris_Paint(object sender, EventArgs e)
        {

        }
        private async void FormunTasarımı()
        {
            string DosyaYolu = Path.GetDirectoryName(Application.ExecutablePath);
            string Background = Path.Combine(DosyaYolu, "Fotograflar", "HesapGiris", "1.png");

            if (File.Exists(Background))
            {
                this.BackgroundImage = new Bitmap(Background);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                this.Hide();
                using (HttpClient client = new HttpClient())
                {
                    string imageUrl = "https://r4.wallpaperflare.com/wallpaper/9/519/764/mountains-best-for-desktop-background-wallpaper-108caaf6ca86b2f5c5a22ff335d6690c.jpg";
                    byte[] imageBytes = await client.GetByteArrayAsync(imageUrl);
                    using (var ms = new System.IO.MemoryStream(imageBytes))
                    {
                        backgroundBitmap = new Bitmap(Image.FromStream(ms));
                    }
                    if (backgroundBitmap != null)
                    {
                        this.Invalidate();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Resim yüklenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void HesapGiris_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F5)
                { this.Refresh(); }
                if (e.KeyCode == Keys.X && e.Alt)
                {
                    DialogResult Cevap = MessageBox.Show("Çıkıs Yapılsınmı", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (Cevap == DialogResult.Yes) { this.Close(); }
                }
                if (e.KeyCode == Keys.Up)
                {
                }
                if (e.KeyCode == Keys.Down)
                {
                }
            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.StackTrace, 0);
            }
        }
        private async void HesapGiris_Load(object sender, EventArgs e)
        {
            await Task.Delay(100);
            HesapGiris_Resize(sender, e);
        }
        private void HesapGiris_Resize(object sender, EventArgs e)
        {
            int GroupBoxX = (this.Width) - (guna2GroupBox1.Width);
            int GroupBoxY = (this.Height) - (guna2GroupBox1.Height);
            guna2GroupBox1.Location = new Point(GroupBoxX / 2, GroupBoxY / 2);
        }

        private void guna2Button1_MouseHover(object sender, EventArgs e)
        {
            guna2Button1.FillColor = Color.Turquoise;
        }

        private void guna2Button1_MouseLeave(object sender, EventArgs e)
        {
            guna2Button1.FillColor = Color.Cyan;
        }
        private string connectionString = "Server=localhost;Database=personeltakipsistemi,297,629,2373;Uid=root;Pwd=;";
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string ad = guna2TextBox1.Text;
            string sifre = guna2TextBox2.Text;

            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Adınızı ve Sifrenizi Giriniz", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "SELECT Yetki FROM hesapgirisi WHERE BINARY Ad = @Ad AND BINARY Sifre = @Sifre";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Ad", ad);
                            cmd.Parameters.AddWithValue("@Sifre", sifre);
                            // Yetki değerini al
                            var result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                string yetki = result.ToString(); //yetkiyi string olarak al hata verirse diye deger olmazsa 'bilinmiyor' der

                                this.Hide();
                                AnaSayfa Baslat = new AnaSayfa(ad, yetki);
                                Baslat.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Adınızı ve sifrenizi dogru Yazınız", "Kücük Büyük Harfe Dikkate ediniz", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Hata.Hatalogla(ex.StackTrace, 0);
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(guna2TextBox1.Text))
            {
                MessageBox.Show("Lütfen Hesap Giriniz");
            }
            else {
                this.Hide();
                AnaSayfa Baslat = new AnaSayfa(guna2TextBox1.Text, "Normal");
                Baslat.ShowDialog();
                this.Close();
            }
        }
    }
}
