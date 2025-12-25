using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Org.BouncyCastle.Pkcs;
using MySql.Data.MySqlClient;
using Guna.UI2.WinForms;
using System.Reflection.Metadata;
using System.IO;
using Microsoft.VisualBasic.ApplicationServices;
using System.Web;
using System.Data.SqlClient;
using System.Diagnostics;


namespace Personel_Takip_Sistemi_Resül_Can_Baran_2025
{
    public partial class AnaSayfa : Form
    {
        HataLogla Hata = new HataLogla();
        private readonly string personelConnectionString = "Server=localhost;Database=PersonelTakipSistemi,297,629,2373;Uid=root;Pwd=;";
        string KullanıcıAdı = "";
        string KullanıcıYetkisi = "";
        private string currentPhotoPath = "";

        public AnaSayfa(string GelenAd, string GelenYetki)
        {
            InitializeComponent();
            FotograflarıYükle();
            FormunDüzeni();
            YetkileriDüzenle(GelenAd, GelenYetki);
            VerileriAyarla();
            // Fotograf klasörünü oluştur
            Directory.CreateDirectory(Path.Combine(Application.StartupPath, @"Fotograflar\Ana Sayfa\Kisi Kaydi"));

            // Meslek combobox'ını doldur
            guna2ComboBox1.Items.AddRange(new[] { "Yazılım Geliştirici", "Doktor", "Mühendis", "Öğretmen", "Hemşire", "Mimar", "Avukat", "Muhasebeci", "Pilot", "Polis", "İtfaiyeci", "Psikolog", "Eczacı", "Diş Hekimi", "Veteriner", "Gazeteci", "Grafiker", "İnsan Kaynakları Uzmanı", "Pazarlama Uzmanı", "Satış Temsilcisi", "Web Tasarımcı", "Sistem Yöneticisi", "Veri Analisti", "Elektrik Teknisyeni", "İnşaat Mühendisi", "Makine Mühendisi", "Endüstri Mühendisi", "Mimari Tasarımcı", "İç Mimar", "Fotoğrafçı", "Şef", "Aşçı", "Garson", "Otel Yöneticisi", "Tur Rehberi", "Sosyal Medya Uzmanı", "İçerik Yazarı", "Editör", "Çevirmen", "Sanatçı", "Müzisyen", "Oyuncu", "Spor Antrenörü", "Fitness Eğitmeni", "Kuaför", "Güzellik Uzmanı", "Elektronik Teknisyeni", "Tamirci", "Kamyon Şoförü", "Kurye" });

            // Departman combobox'ını doldur
            guna2ComboBox2.Items.AddRange(new[] { "Yönetim Kurulu", "Genel Müdürlük", "İnsan Kaynakları", "Muhasebe ve Finans", "Satış ve Pazarlama", "Üretim", "Kalite Kontrol", "Ar-Ge", "Bilgi İşlem", "IT Destek", "Yazılım Geliştirme", "Sistem Yönetimi", "Ağ Yönetimi", "Veri Analitiği", "Müşteri Hizmetleri", "Teknik Destek", "Satış Sonrası Hizmet", "Lojistik", "Tedarik Zinciri", "Depo Yönetimi", "Dağıtım", "Ürün Yönetimi", "Proje Yönetimi", "İş Geliştirme", "Strateji ve Planlama", "Hukuk Müşavirliği", "İdari İşler", "Güvenlik", "Bakım ve Onarım", "Temizlik Hizmetleri", "Yemekhane", "Ulaşım", "Eğitim ve Geliştirme", "İç Denetim", "Risk Yönetimi", "Kurumsal İletişim", "Halkla İlişkiler", "Medya ve Tanıtım", "Dijital Pazarlama", "E-Ticaret", "Uluslararası İlişkiler", "İhracat", "İthalat", "Kalite Güvence", "Test ve Doğrulama", "Teknik Çizim", "Tasarım", "İçerik Yönetimi", "Sosyal Medya Yönetimi", "SEO" });
            Kullanıcı_Yetkisi.Items.AddRange(new[] { "Admin", "Düzenleyici", "Normal" });
            guna2DataGridView3.ColumnHeadersVisible = true;
            guna2DataGridView3.ColumnHeadersHeight = 30;
            guna2DataGridView3.ColumnHeadersDefaultCellStyle.Padding = new Padding(2);
            guna2DataGridView3.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
            guna2DataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            guna2DataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            guna2DataGridView3.ReadOnly = true;
            guna2DataGridView3.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Cyan;
            guna2DataGridView3.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            guna2DataGridView3.AllowUserToResizeColumns = false;
        }
        private async void FormuOrtala()
        {
            try
            {

                await Task.Delay(50);
                int ekranX = Screen.PrimaryScreen.Bounds.Width;
                int ekranY = Screen.PrimaryScreen.Bounds.Height;
                int konumX = (ekranX - this.Width) / 2;
                int konumY = (ekranY - this.Height) / 2;
                this.Location = new Point(konumX, konumY);
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }
        private void FotograflarıYükle()
        {
            string DosyaYolu = Path.GetDirectoryName(Application.ExecutablePath);
            string Dosya = Path.Combine(DosyaYolu, "Fotograflar", "Ana Sayfa", "İletişim", "Github.png");
            if (File.Exists(Dosya))
            {
                guna2PictureBox2.Image = Image.FromFile(Dosya);
                guna2PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                //guna2CirclePictureBox1
            }
            string Dosya2 = Path.Combine(DosyaYolu, "Fotograflar", "Ana Sayfa", "İletişim", "Youtube.png");
            if (File.Exists(Dosya2))
            {
                guna2CirclePictureBox1.Image = Image.FromFile(Dosya2);
                guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            string Dosya3 = Path.Combine(DosyaYolu, "Fotograflar", "Ana Sayfa", "İletişim", "Telegram.png");
            if (File.Exists(Dosya3))
            {
                guna2CirclePictureBox2.Image = Image.FromFile(Dosya3);
                guna2CirclePictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            string Dosya4 = Path.Combine(DosyaYolu, "Fotograflar", "Ana Sayfa", "İletişim", "Linkedin.png");
            if (File.Exists(Dosya4))
            {
                guna2CirclePictureBox3.Image = Image.FromFile(Dosya4);
                guna2CirclePictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            string DosyaYolu2 = Path.GetDirectoryName(Application.ExecutablePath);
            string Dosya5 = Path.Combine(DosyaYolu2, "Fotograflar", "Ana Sayfa", "AnaSayfa.png");
            //AnaSayfa.png
            if (File.Exists(Dosya5))
            {
                Menü_tabPage1.BackgroundImage = Image.FromFile(Dosya5);
                Menü_tabPage1.BackgroundImageLayout = ImageLayout.Stretch;
            }



        }
        private async void VerileriAyarla()
        {
            YukleVerileriAsync1();
            YukleVerileriAsync2();
        }

        private async Task YukleVerileriAsync2()
        {
            try
            {
                using var connection = new MySqlConnection(personelConnectionString);
                await connection.OpenAsync();

                var cmd = new MySqlCommand("SELECT ID, TC, Ad, Soyad, Email, Telefon, DogumTarihi, IseGirisTarihi, Departman, Meslek, IBAN, Verisi FROM PersonelTakip ORDER BY ID", connection);
                var adapter = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                guna2DataGridView2.DataSource = dt;
                guna2DataGridView2.Columns["ID"].HeaderText = "ID";
                guna2DataGridView2.Columns["TC"].HeaderText = "TC";
                guna2DataGridView2.Columns["Ad"].HeaderText = "Ad";
                guna2DataGridView2.Columns["Soyad"].HeaderText = "Soyad";
                guna2DataGridView2.Columns["Email"].HeaderText = "Email";
                guna2DataGridView2.Columns["Telefon"].HeaderText = "Telefon";
                guna2DataGridView2.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                guna2DataGridView2.Columns["IseGirisTarihi"].HeaderText = "İşe Giriş Tarihi";
                guna2DataGridView2.Columns["Departman"].HeaderText = "Departman";
                guna2DataGridView2.Columns["Meslek"].HeaderText = "Meslek";
                guna2DataGridView2.Columns["IBAN"].HeaderText = "IBAN";
                guna2DataGridView2.Columns["Verisi"].HeaderText = "Fotoğraf";

                guna2DataGridView2.ColumnHeadersVisible = true;
                guna2DataGridView2.ColumnHeadersHeight = 30;
                guna2DataGridView2.ColumnHeadersDefaultCellStyle.Padding = new Padding(2);
                guna2DataGridView2.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
                guna2DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                guna2DataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                guna2DataGridView2.ReadOnly = true;
                guna2DataGridView2.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Cyan;
                guna2DataGridView2.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
                guna2DataGridView2.AllowUserToResizeColumns = false;

                guna2DataGridView3.DataSource = dt;
                guna2DataGridView3.Columns["ID"].HeaderText = "ID";
                guna2DataGridView3.Columns["TC"].HeaderText = "TC";
                guna2DataGridView3.Columns["Ad"].HeaderText = "Ad";
                guna2DataGridView3.Columns["Soyad"].HeaderText = "Soyad";
                guna2DataGridView3.Columns["Email"].HeaderText = "Email";
                guna2DataGridView3.Columns["Telefon"].HeaderText = "Telefon";
                guna2DataGridView3.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                guna2DataGridView3.Columns["IseGirisTarihi"].HeaderText = "İşe Giriş Tarihi";
                guna2DataGridView3.Columns["Departman"].HeaderText = "Departman";
                guna2DataGridView3.Columns["Meslek"].HeaderText = "Meslek";
                guna2DataGridView3.Columns["IBAN"].HeaderText = "IBAN";
                guna2DataGridView3.Columns["Verisi"].HeaderText = "Fotoğraf";
                guna2DataGridView3.ColumnHeadersVisible = true;
                guna2DataGridView3.ColumnHeadersHeight = 30;
                guna2DataGridView3.ColumnHeadersDefaultCellStyle.Padding = new Padding(2);
                guna2DataGridView3.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
                guna2DataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                guna2DataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                guna2DataGridView3.ReadOnly = true;
                guna2DataGridView3.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Cyan;
                guna2DataGridView3.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
                guna2DataGridView3.AllowUserToResizeColumns = false;

            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.Message, 0);
            }
        }
        private async void FormunDüzeni()
        {
            try
            {
                guna2acıklama.Text = "2025'de aldıgımız Personel Takip Sistemi Github Üzerinden Yayınlandı Githubdan Almak icin fotografa cift tıklayın \n \n Programın amacı personel işlemleri yapmaya olanak saglar ayrıca kimlerin geldigini öğrenebilirsiniz \n  ";
                guna2TextBox6.Enabled = false;
                this.Size = new Size(1400, 800);
                guna2Button2.Size = new Size(guna2DateTimePicker3.Width, guna2DateTimePicker3.Height);
                guna2Button2.Location = new Point(0, (guna2DateTimePicker3.Location.Y + (guna2DateTimePicker3.Height)));
                await Task.Delay(10);
                guna2Button2.Size = new Size(guna2DateTimePicker3.Width, guna2DateTimePicker3.Height);
                guna2Button2.Location = new Point(0, (guna2DateTimePicker3.Location.Y + (guna2DateTimePicker3.Height)));

                // GroupBox ayarlamaları
                foreach (Control control in KisiYoklama.Controls.OfType<GroupBox>().ToList())
                {
                    if (control.Name == "YoklamaGroupBox" || control.Text.Contains("Personel Listesi"))
                    {
                        // GroupBox boyutunu ve konumunu ayarla
                        control.Size = new Size(guna2Button2.Width, KisiYoklama.Height - (guna2Button2.Height + guna2DateTimePicker3.Height + 30));
                        control.Location = new Point(20, (guna2Button2.Location.Y + guna2Button2.Height + 10));

                        // GroupBox içindeki Panel'i bul ve ayarla
                        foreach (Control panelControl in control.Controls.OfType<Panel>().ToList())
                        {
                            panelControl.Size = new Size(control.Width - 30, control.Height - 40);
                            panelControl.Location = new Point(10, 25);

                            // Scrollbar'ı en üste al
                            contentPanel.AutoScrollMinSize = new Size(0, yPosition + 10);

                            // Scrollbar konumunu ayarla
                            contentPanel.VerticalScroll.Value = 0;
                            contentPanel.PerformLayout();
                        }
                    }
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }
        private async Task YukleVerileriAsync1()
        {
            try
            {
                using var connection = new MySqlConnection(personelConnectionString);
                await connection.OpenAsync();

                var cmd = new MySqlCommand("SELECT ID, Ad, Sifre, Yetki FROM HesapGirisi ORDER BY ID", connection);
                var adapter = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                guna2DataGridView1.DataSource = dt;
                guna2DataGridView1.ColumnHeadersVisible = true;
                guna2DataGridView1.ColumnHeadersHeight = 30;
                guna2DataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(2);
                guna2DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Cyan;
                guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                guna2DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                guna2DataGridView1.ReadOnly = true;
                guna2DataGridView1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Cyan;
                guna2DataGridView1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
                guna2DataGridView1.AllowUserToResizeColumns = false;
                guna2DataGridView1.Columns["ID"].HeaderText = "ID";
                guna2DataGridView1.Columns["Ad"].HeaderText = "Ad";
                guna2DataGridView1.Columns["Sifre"].HeaderText = "Şifre";
                guna2DataGridView1.Columns["Yetki"].HeaderText = "Yetki";


            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.Message, 0);
            }
        }

        private async void YetkileriDüzenle(string ad, string yetki)
        {
            try
            {
                KullanıcıAdı = ad;
                KullanıcıYetkisi = yetki;
                if (KullanıcıYetkisi == "Admin") {
                    Kullanıcı_Ekle.Enabled = true;
                    Kullanıcı_Sil.Enabled = true;
                    Kullanıcı_Düzenle.Enabled = true;
                    Personel_Ekle.Enabled = true;
                    Personel_Sil.Enabled = true;
                    Personel_Düzenle.Enabled = true;
                    guna2Button2.Enabled = true;
                } else if (KullanıcıYetkisi == "Düzenleyici") {
                    Kullanıcı_Ekle.Enabled = false;
                    Kullanıcı_Sil.Enabled = false;
                    Kullanıcı_Düzenle.Enabled = false;
                    Personel_Ekle.Enabled = false;
                    Personel_Sil.Enabled = false;
                    Personel_Düzenle.Enabled = false;
                    guna2Button2.Enabled = false;
                } else if (KullanıcıYetkisi== "Normal") {
                    Kullanıcı_Ekle.Enabled = false;
                    Kullanıcı_Sil.Enabled = false;
                    Kullanıcı_Düzenle.Enabled = false;
                    Personel_Ekle.Enabled = false;
                    Personel_Sil.Enabled = false;
                    Personel_Düzenle.Enabled = false;
                    guna2Button2.Enabled = false;
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private async void AnaSayfa_Load(object sender, EventArgs e)
        {
            FormuOrtala();
            await Task.Delay(1000);
            BugunkuDurumlariYukle();
        }

        private async void Kullanıcı_Düzenle_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen düzenlenecek satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(Kullanıcı_Adı.Text) || string.IsNullOrWhiteSpace(Kullanıcı_Sifresi.Text) || Kullanıcı_Yetkisi.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var id = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["ID"].Value);
                var result = MessageBox.Show("TextBox'lardaki değerleri güncellemek için 'Evet'e basın.", "Düzenle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using var connection = new MySqlConnection(personelConnectionString);
                        await connection.OpenAsync();

                        var cmd = new MySqlCommand("UPDATE HesapGirisi SET Ad = @Ad, Sifre = @Sifre, Yetki = @Yetki WHERE ID = @ID", connection);
                        cmd.Parameters.AddWithValue("@Ad", Kullanıcı_Adı.Text.Trim());
                        cmd.Parameters.AddWithValue("@Sifre", Kullanıcı_Sifresi.Text.Trim());
                        cmd.Parameters.AddWithValue("@Yetki", Kullanıcı_Yetkisi.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ID", id);
                        await cmd.ExecuteNonQueryAsync();

                        MessageBox.Show("Kullanıcı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Kullanıcı_Adı.Clear(); Kullanıcı_Sifresi.Clear(); Kullanıcı_Yetkisi.SelectedIndex = -1;
                        await YukleVerileriAsync1();
                    }
                    catch (Exception ex)
                    {
                        Hata.Hatalogla(ex.Message, 0);
                    }
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var selectedRow = guna2DataGridView1.Rows[e.RowIndex];
                    Kullanıcı_Adı.Text = selectedRow.Cells["Ad"].Value?.ToString() ?? "";
                    Kullanıcı_Sifresi.Text = selectedRow.Cells["Sifre"].Value?.ToString() ?? "";
                    Kullanıcı_Yetkisi.SelectedItem = selectedRow.Cells["Yetki"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private async void Kullanıcı_Sil_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var id = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["ID"].Value);
                var result = MessageBox.Show("Seçili kullanıcıyı silmek istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using var connection = new MySqlConnection(personelConnectionString);
                        await connection.OpenAsync();

                        var cmd = new MySqlCommand("DELETE FROM HesapGirisi WHERE ID = @ID", connection);
                        cmd.Parameters.AddWithValue("@ID", id);
                        await cmd.ExecuteNonQueryAsync();

                        MessageBox.Show("Kullanıcı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Kullanıcı_Adı.Clear(); Kullanıcı_Sifresi.Clear(); Kullanıcı_Yetkisi.SelectedIndex = -1;
                        await YukleVerileriAsync1();
                    }
                    catch (Exception ex)
                    {
                        Hata.Hatalogla(ex.Message, 0);
                    }
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private async void Kullanıcı_Ekle_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(Kullanıcı_Adı.Text) || string.IsNullOrWhiteSpace(Kullanıcı_Sifresi.Text) || Kullanıcı_Yetkisi.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    using var connection = new MySqlConnection(personelConnectionString);
                    await connection.OpenAsync();

                    var cmd = new MySqlCommand("INSERT INTO HesapGirisi (Ad, Sifre, Yetki) VALUES (@Ad, @Sifre, @Yetki)", connection);
                    cmd.Parameters.AddWithValue("@Ad", Kullanıcı_Adı.Text.Trim());
                    cmd.Parameters.AddWithValue("@Sifre", Kullanıcı_Sifresi.Text.Trim());
                    cmd.Parameters.AddWithValue("@Yetki", Kullanıcı_Yetkisi.SelectedItem.ToString());
                    await cmd.ExecuteNonQueryAsync();

                    MessageBox.Show("Kullanıcı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Kullanıcı_Adı.Clear(); Kullanıcı_Sifresi.Clear(); Kullanıcı_Yetkisi.SelectedIndex = -1;
                    await YukleVerileriAsync1();
                }
                catch (Exception ex)
                {
                    Hata.Hatalogla(ex.Message, 0);
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private async void Personel_Ekle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text) ||
                    string.IsNullOrWhiteSpace(guna2TextBox3.Text))
                {
                    MessageBox.Show("Lütfen TC, Ad ve Soyad alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string photoFileName = "";

                    if (!string.IsNullOrEmpty(currentPhotoPath) && File.Exists(currentPhotoPath))
                    {
                        string photoDir = Path.Combine(Application.StartupPath, @"Fotograflar\Ana Sayfa\Kisi Kaydi");
                        Directory.CreateDirectory(photoDir);
                        photoFileName = GenerateUniquePhotoName(photoDir);
                        string destinationPath = Path.Combine(photoDir, photoFileName);
                        File.Copy(currentPhotoPath, destinationPath, true);
                    }
                    if (!string.IsNullOrEmpty(@"Fotograflar\Ana Sayfa\Kisi Kaydi\" + currentPhotoPath) && File.Exists(@"Fotograflar\Ana Sayfa\Kisi Kaydi\" + currentPhotoPath))
                    {
                        photoFileName = currentPhotoPath;
                    }

                    using var connection = new MySqlConnection(personelConnectionString);
                    await connection.OpenAsync();

                    var cmd = new MySqlCommand(
                        @"INSERT INTO PersonelTakip (TC, Ad, Soyad, Email, Telefon, DogumTarihi, IseGirisTarihi, Departman, Meslek, IBAN, Verisi) 
              VALUES (@TC, @Ad, @Soyad, @Email, @Telefon, @DogumTarihi, @IseGirisTarihi, @Departman, @Meslek, @Iban, @Verisi)", connection);
                    cmd.Parameters.AddWithValue("@TC", guna2TextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@Ad", guna2TextBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@Soyad", guna2TextBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(guna2TextBox4.Text) ? (object)DBNull.Value : guna2TextBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrWhiteSpace(guna2TextBox5.Text) ? (object)DBNull.Value : guna2TextBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@DogumTarihi", guna2DateTimePicker1.Value.Date == DateTime.Today ? (object)DBNull.Value : guna2DateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@IseGirisTarihi", guna2DateTimePicker2.Value.Date == DateTime.Today ? (object)DBNull.Value : guna2DateTimePicker2.Value.Date);
                    cmd.Parameters.AddWithValue("@Departman", guna2ComboBox2.SelectedItem == null ? (object)DBNull.Value : guna2ComboBox2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Meslek", guna2ComboBox1.SelectedItem == null ? (object)DBNull.Value : guna2ComboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Iban", string.IsNullOrWhiteSpace(guna2TextBox7.Text) ? (object)DBNull.Value : guna2TextBox7.Text.Trim());
                    cmd.Parameters.AddWithValue("@Verisi", string.IsNullOrWhiteSpace(photoFileName) ? (object)DBNull.Value : photoFileName);
                    await cmd.ExecuteNonQueryAsync();

                    MessageBox.Show("Personel eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    FormuTemizle();
                    await YukleVerileriAsync2();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lütfen Tc Numaranızı Dogru Giriniz Baskasıyla Çakışmakta");
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private async void Personel_Sil_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView2.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen silinecek satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var id = Convert.ToInt32(guna2DataGridView2.SelectedRows[0].Cells["ID"].Value);
                var result = MessageBox.Show("Seçili personeli silmek istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using var connection = new MySqlConnection(personelConnectionString);
                        await connection.OpenAsync();

                        var cmd = new MySqlCommand("DELETE FROM PersonelTakip WHERE ID = @ID", connection);
                        cmd.Parameters.AddWithValue("@ID", id);
                        await cmd.ExecuteNonQueryAsync();

                        MessageBox.Show("Personel silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormuTemizle();
                        await YukleVerileriAsync2();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private async void Personel_Düzenle_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView2.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen düzenlenecek satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text) ||
                    string.IsNullOrWhiteSpace(guna2TextBox3.Text))
                {
                    MessageBox.Show("Lütfen TC, Ad ve Soyad alanlarını doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var id = Convert.ToInt32(guna2DataGridView2.SelectedRows[0].Cells["ID"].Value);
                var result = MessageBox.Show("Personel bilgilerini güncellemek için 'Evet'e basın.", "Düzenle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string photoFileName = guna2TextBox6.Text;

                        if (!string.IsNullOrEmpty(currentPhotoPath) && File.Exists(currentPhotoPath) && currentPhotoPath != guna2TextBox6.Text)
                        {
                            string photoDir = Path.Combine(Application.StartupPath, @"Fotograflar\Ana Sayfa\Kisi Kaydi");
                            Directory.CreateDirectory(photoDir);
                            photoFileName = GenerateUniquePhotoName(photoDir);
                            string destinationPath = Path.Combine(photoDir, photoFileName);
                            File.Copy(currentPhotoPath, destinationPath, true);
                        }

                        using var connection = new MySqlConnection(personelConnectionString);
                        await connection.OpenAsync();

                        var cmd = new MySqlCommand(
                            @"UPDATE PersonelTakip SET TC = @TC, Ad = @Ad, Soyad = @Soyad, Email = @Email, Telefon = @Telefon, 
                  DogumTarihi = @DogumTarihi, IseGirisTarihi = @IseGirisTarihi, Departman = @Departman, Meslek = @Meslek, IBAN=@Iban, Verisi = @Verisi 
                  WHERE ID = @ID", connection);
                        cmd.Parameters.AddWithValue("@TC", guna2TextBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Ad", guna2TextBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@Soyad", guna2TextBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(guna2TextBox4.Text) ? (object)DBNull.Value : guna2TextBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefon", string.IsNullOrWhiteSpace(guna2TextBox5.Text) ? (object)DBNull.Value : guna2TextBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@DogumTarihi", guna2DateTimePicker1.Value.Date == DateTime.Today ? (object)DBNull.Value : guna2DateTimePicker1.Value.Date);
                        cmd.Parameters.AddWithValue("@IseGirisTarihi", guna2DateTimePicker2.Value.Date == DateTime.Today ? (object)DBNull.Value : guna2DateTimePicker2.Value.Date);
                        cmd.Parameters.AddWithValue("@Departman", guna2ComboBox2.SelectedItem == null ? (object)DBNull.Value : guna2ComboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Meslek", guna2ComboBox1.SelectedItem == null ? (object)DBNull.Value : guna2ComboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Iban", string.IsNullOrWhiteSpace(guna2TextBox7.Text) ? (object)DBNull.Value : guna2TextBox7.Text.Trim());
                        cmd.Parameters.AddWithValue("@Verisi", string.IsNullOrWhiteSpace(photoFileName) ? (object)DBNull.Value : photoFileName);
                        cmd.Parameters.AddWithValue("@ID", id);
                        await cmd.ExecuteNonQueryAsync();

                        MessageBox.Show("Personel güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FormuTemizle();
                        await YukleVerileriAsync2();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Güncelleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private void guna2DataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    var selectedRow = guna2DataGridView2.Rows[e.RowIndex];
                    guna2TextBox1.Text = selectedRow.Cells["TC"].Value?.ToString() ?? "";
                    guna2TextBox2.Text = selectedRow.Cells["Ad"].Value?.ToString() ?? "";
                    guna2TextBox3.Text = selectedRow.Cells["Soyad"].Value?.ToString() ?? "";
                    guna2TextBox4.Text = selectedRow.Cells["Email"].Value?.ToString() ?? "";
                    guna2TextBox5.Text = selectedRow.Cells["Telefon"].Value?.ToString() ?? "";
                    guna2ComboBox2.SelectedItem = selectedRow.Cells["Departman"].Value?.ToString() ?? "";
                    guna2ComboBox1.SelectedItem = selectedRow.Cells["Meslek"].Value?.ToString() ?? "";
                    guna2TextBox6.Text = selectedRow.Cells["Verisi"].Value?.ToString() ?? "";
                    guna2TextBox7.Text = selectedRow.Cells["IBAN"].Value?.ToString() ?? "";

                    FotoYükle(guna2TextBox6.Text, 1);
                    currentPhotoPath = guna2TextBox6.Text;

                    guna2DateTimePicker1.Value = selectedRow.Cells["DogumTarihi"].Value != DBNull.Value ? Convert.ToDateTime(selectedRow.Cells["DogumTarihi"].Value) : DateTime.Today;
                    guna2DateTimePicker2.Value = selectedRow.Cells["IseGirisTarihi"].Value != DBNull.Value ? Convert.ToDateTime(selectedRow.Cells["IseGirisTarihi"].Value) : DateTime.Today;
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private void Fotoğraf_Ekle_Click(object sender, EventArgs e)
        {
            try
            {
                using var openFileDialog = new OpenFileDialog
                {
                    Filter = "Resim Dosyaları (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                    Title = "Fotoğraf Seç"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentPhotoPath = openFileDialog.FileName;
                    FotoYükle(currentPhotoPath, 0);
                    guna2TextBox6.Text = Path.GetFileName(currentPhotoPath);
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private void Fotoğraf_Değiştir_Click(object sender, EventArgs e)
        {
            try
            {
                using var openFileDialog = new OpenFileDialog
                {
                    Filter = "Resim Dosyaları (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                    Title = "Yeni Fotoğraf Seç"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentPhotoPath = openFileDialog.FileName;
                    FotoYükle(currentPhotoPath, 0);
                    guna2TextBox6.Text = Path.GetFileName(currentPhotoPath);
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private void FotoYükle(string photoInfo, int tip)
        {
            try
            {
                if (tip == 1) // Veritabanından yükleme
                {
                    if (!string.IsNullOrEmpty(photoInfo))
                    {
                        string photoDir = Path.Combine(Application.StartupPath, @"Fotograflar\Ana Sayfa\Kisi Kaydi");
                        string photoPath = Path.Combine(photoDir, photoInfo);

                        if (File.Exists(photoPath))
                        {
                            guna2PictureBox1.Image = Image.FromFile(photoPath);
                        }
                        else
                        {
                            guna2PictureBox1.Image = null;
                        }
                    }
                    else
                    {
                        guna2PictureBox1.Image = null;
                    }
                }
                else // Dosya yolu ile yükleme
                {
                    if (File.Exists(photoInfo))
                    {
                        guna2PictureBox1.Image = Image.FromFile(photoInfo);
                    }
                    else
                    {
                        guna2PictureBox1.Image = null;
                    }
                }

                guna2PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            catch (Exception ex)
            {
                guna2PictureBox1.Image = null;
                Hata.Hatalogla(ex.Message, 0);
            }
        }

        private string GenerateUniquePhotoName(string photoDir)
        {
            int counter = 1;
            string fileName;
            do
            {
                fileName = $"personel_{DateTime.Now:yyyyMMdd}_{counter}.png";
                counter++;
            } while (File.Exists(Path.Combine(photoDir, fileName)));
            return fileName;
        }

        private void FormuTemizle()
        {
            try
            {
                guna2TextBox1.Clear();
                guna2TextBox2.Clear();
                guna2TextBox3.Clear();
                guna2TextBox4.Clear();
                guna2TextBox5.Clear();
                guna2TextBox6.Clear();
                guna2TextBox7.Clear();
                guna2ComboBox1.SelectedIndex = -1;
                guna2ComboBox2.SelectedIndex = -1;
                guna2DateTimePicker1.Value = DateTime.Today;
                guna2DateTimePicker2.Value = DateTime.Today;
                guna2PictureBox1.Image = null;
                currentPhotoPath = "";
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }

        private void guna2PictureBox1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (!(guna2PictureBox1.Image == null))
                {
                    Fotografıincele(guna2TextBox6.Text);
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }
        private void Fotografıincele(string fotograf)
        {
            try
            {

                string photoDir = Path.Combine(Application.StartupPath, @"Fotograflar\Ana Sayfa\Kisi Kaydi\");
                if (File.Exists(photoDir + fotograf))
                {
                    Form YeniForm = new Form() { WindowState = FormWindowState.Maximized, FormBorderStyle = FormBorderStyle.None };
                    Button Çıkıs = new Button() { Size = new Size(100, 40), Location = new Point(10, 10), Text = "Görseli Kapat" };
                    Çıkıs.Click += (object sender, EventArgs e) => YeniForm.Close();
                    YeniForm.Controls.Add(Çıkıs);
                    YeniForm.BackgroundImage = Image.FromFile(photoDir + "" + fotograf);
                    YeniForm.BackgroundImageLayout = ImageLayout.Zoom;
                    YeniForm.ShowDialog();

                }
                else { MessageBox.Show("Fotografı Bulamadık Lütfen fotograf ekleyiniz"); }

            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }
        private GroupBox groupBox;
        int yPosition = 10;
        private Panel contentPanel;
        private string Durum = "Geldi";
        private async void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Eğer groupbox zaten varsa sil
                foreach (Control control in KisiYoklama.Controls.OfType<GroupBox>().ToList())
                {
                    if (control.Name == "YoklamaGroupBox" || control.Text.Contains("Personel Listesi"))
                    {
                        KisiYoklama.Controls.Remove(control);
                        control.Dispose();
                    }
                }

                // MySQL bağlantısı
                using (MySqlConnection connection = new MySqlConnection("server=localhost;database=personeltakipsistemi,297,629,2373;uid=root;pwd='';"))
                {
                    await connection.OpenAsync();

                    // PersonelTakip tablosundaki TÜM verileri al
                    string selectQuery = @"
                SELECT TC, Ad, Soyad, Telefon 
                FROM PersonelTakip";

                    List<Personel> personeller = new List<Personel>();

                    using (MySqlCommand cmd = new MySqlCommand(selectQuery, connection))
                    using (MySqlDataReader reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            personeller.Add(new Personel
                            {
                                TC = reader["TC"].ToString(),
                                Ad = reader["Ad"].ToString(),
                                Soyad = reader["Soyad"].ToString(),
                                Telefon = reader["Telefon"].ToString()
                            });
                        }
                    }

                    // Kaç kişi olduğunu MessageBox ile göster
                    int kisiSayisi = personeller.Count;

                    // Tarih bazlı tablo oluştur
                    string tableName = $"personel_{guna2DateTimePicker3.Value:yyyyMMdd}";

                    await new MySqlCommand($@"
                CREATE TABLE IF NOT EXISTS {tableName} (
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    TC VARCHAR(11) NOT NULL UNIQUE,
                    Ad VARCHAR(50) NOT NULL,
                    Soyad VARCHAR(50) NOT NULL,
                    Telefon VARCHAR(15),
                    Durum VARCHAR(20) DEFAULT '{Durum.ToString()}'
                ) CHARACTER SET utf8mb4", connection).ExecuteNonQueryAsync();

                    // Yeni tabloya TÜM personelleri ekle (eğer yoksa)
                    foreach (var personel in personeller)
                    {
                        string insertQuery = $@"
                    INSERT IGNORE INTO {tableName} (TC, Ad, Soyad, Telefon) 
                    VALUES (@TC, @Ad, @Soyad, @Telefon)";

                        using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, connection))
                        {
                            insertCmd.Parameters.AddWithValue("@TC", personel.TC);
                            insertCmd.Parameters.AddWithValue("@Ad", personel.Ad);
                            insertCmd.Parameters.AddWithValue("@Soyad", personel.Soyad);
                            insertCmd.Parameters.AddWithValue("@Telefon", personel.Telefon);

                            await insertCmd.ExecuteNonQueryAsync();
                        }
                    }

                    // Şimdi GroupBox'ı oluştur ve ekle
                    GroupBox groupBox = new GroupBox();
                    groupBox.Name = "YoklamaGroupBox";
                    groupBox.Text = $"Personel Listesi - {guna2DateTimePicker3.Value:dd.MM.yyyy} (Toplam: {kisiSayisi} kişi)";
                    groupBox.BackColor = Color.Transparent;

                    // GroupBox boyutunu ayarla
                    groupBox.Size = new Size(guna2Button2.Width, KisiYoklama.Height - (guna2Button2.Height + guna2DateTimePicker3.Height + 30));
                    groupBox.Location = new Point(20, (guna2Button2.Location.Y + guna2Button2.Height + 10));

                    // Panel oluştur (içerik için)
                    Panel contentPanel = new Panel();
                    contentPanel.Location = new Point(10, 25);
                    contentPanel.Size = new Size(groupBox.Width - 30, groupBox.Height - 40);
                    contentPanel.AutoScroll = true;
                    contentPanel.BackColor = Color.Transparent;

                    KisiYoklama.Controls.Add(groupBox);
                    groupBox.Controls.Add(contentPanel);

                    // Panel içinde TÜM personelleri göster
                    int yPosition = 10;

                    foreach (var personel in personeller)
                    {
                        // Durum Combobox'ı - Yazı boyutu büyütüldü
                        ComboBox durumComboBox = new ComboBox();
                        durumComboBox.Items.AddRange(new[] { "Geldi", "Gelmedi", "İzinli", "Raporlu", "Yarım Gün", "Geç kaldı", "Tatil" });
                        durumComboBox.SelectedItem = $"{Durum.ToString()}";
                        durumComboBox.Size = new Size(90, 30);
                        durumComboBox.Location = new Point(20, yPosition);
                        durumComboBox.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                        durumComboBox.Tag = personel.TC;
                        durumComboBox.SelectedIndexChanged += async (s, ev) => await DurumComboBox_SelectedIndexChanged(s, ev, tableName);

                        // TC Label - Yazı boyutu büyütüldü
                        Label tcLabel = new Label();
                        tcLabel.Text = $"TC: {personel.TC}";
                        tcLabel.AutoSize = true;
                        tcLabel.Location = new Point(120, yPosition + 5);
                        tcLabel.BackColor = Color.Transparent;
                        tcLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);

                        // Ad Soyad Label - Yazı boyutu büyütüldü
                        Label adSoyadLabel = new Label();
                        adSoyadLabel.Text = $"{personel.Ad} {personel.Soyad}";
                        adSoyadLabel.AutoSize = true;
                        adSoyadLabel.Location = new Point(250, yPosition + 5);
                        adSoyadLabel.BackColor = Color.Transparent;
                        adSoyadLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);

                        // Telefon Label - Yazı boyutu büyütüldü
                        Label telefonLabel = new Label();
                        telefonLabel.Text = $"Tel: {personel.Telefon}";
                        telefonLabel.AutoSize = true;
                        telefonLabel.Location = new Point(420, yPosition + 5);
                        telefonLabel.BackColor = Color.Transparent;
                        telefonLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);

                        // Mevcut durumu kontrol et ve combobox'ı ayarla
                        await MevcutDurumuYukle(durumComboBox, tableName, personel.TC);

                        // Kontrolleri panel'e ekle
                        contentPanel.Controls.Add(durumComboBox);
                        contentPanel.Controls.Add(tcLabel);
                        contentPanel.Controls.Add(adSoyadLabel);
                        contentPanel.Controls.Add(telefonLabel);

                        yPosition += 40;
                    }

                    // Panel yüksekliğini ayarla (scroll için)
                    contentPanel.AutoScrollMinSize = new Size(0, yPosition + 10);

                    // Scrollbar konumunu ayarla
                    contentPanel.VerticalScroll.Value = 0;
                    contentPanel.PerformLayout();
                    BugunkuDurumlariYukle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async Task MevcutDurumuYukle(ComboBox comboBox, string tableName, string tc)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection("server=localhost;database=personeltakipsistemi,297,629,2373;uid=root;pwd='';"))
                {
                    await connection.OpenAsync();

                    string selectQuery = $@"
                SELECT Durum 
                FROM {tableName} 
                WHERE TC = @TC";

                    using (MySqlCommand cmd = new MySqlCommand(selectQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@TC", tc);
                        var result = await cmd.ExecuteScalarAsync();

                        if (result != null)
                        {
                            string durum = result.ToString();
                            comboBox.SelectedItem = durum ?? $"{Durum.ToString()}";
                            BugunkuDurumlariYukle();
                            // Duruma göre renk ayarla
                            switch (durum)
                            {
                                case "Geldi":
                                    comboBox.BackColor = Color.LightGreen;
                                    break;
                                case "İzinli":
                                    comboBox.BackColor = Color.LightBlue;
                                    break;
                                case "Raporlu":
                                    comboBox.BackColor = Color.Cyan;
                                    break;
                                case "Yarım Gün":
                                    comboBox.BackColor = Color.Green;
                                    break;
                                case "Geç kaldı":
                                    comboBox.BackColor = Color.Salmon;
                                    break;
                                case "Tatil":
                                    comboBox.BackColor = Color.Yellow;
                                    break;
                                default:
                                    comboBox.BackColor = Color.Red;
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Durum yükleme hatası: {ex.Message}");
            }

        }

        private async Task DurumComboBox_SelectedIndexChanged(object sender, EventArgs e, string tableName)
        {
            try
            {
                ComboBox comboBox = (ComboBox)sender;
                string tc = comboBox.Tag.ToString();
                string durum = comboBox.SelectedItem?.ToString() ?? $"{Durum.ToString()}";

                using (MySqlConnection connection = new MySqlConnection("server=localhost;database=personeltakipsistemi,297,629,2373;uid=root;pwd='';"))
                {
                    await connection.OpenAsync();

                    string updateQuery = $@"
                UPDATE {tableName} 
                SET Durum = @Durum 
                WHERE TC = @TC";

                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@Durum", durum);
                        cmd.Parameters.AddWithValue("@TC", tc);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
                BugunkuDurumlariYukle();

                // Duruma göre renk değiştir
                switch (durum)
                {
                    case "Geldi":
                        comboBox.BackColor = Color.LightGreen;
                        break;
                    case "İzinli":
                        comboBox.BackColor = Color.LightBlue;
                        break;
                    case "Raporlu":
                        comboBox.BackColor = Color.Cyan;
                        break;
                    case "Yarım Gün":
                        comboBox.BackColor = Color.Green;
                        break;
                    case "Tatil":
                        comboBox.BackColor = Color.Yellow;
                        break;
                    case "Geç kaldı":
                        comboBox.BackColor = Color.Salmon;
                        break;
                    default:
                        comboBox.BackColor = Color.Red;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Durum güncelleme hatası: {ex.Message}");
            }

        }

        // Personel class'ı
        public class Personel
        {
            public string TC { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string Telefon { get; set; }
        }

        private void AnaSayfa_Resize(object sender, EventArgs e)
        {
            FormunDüzeni();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            guna2Button1.Dock = DockStyle.Fill;
            guna2Button1.Visible = true;


        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }
        string Maasİsim = "";
        string MaasSoyad = "";
        string Maasisimvesoyad = "";
        private void guna2DataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Maasisimvesoyad = "";
                Maasİsim = "";
                MaasSoyad = "";
                if (e.RowIndex >= 0)
                {
                    var selectedRow = guna2DataGridView2.Rows[e.RowIndex];
                    guna2TCTxtbox.Text = selectedRow.Cells["TC"].Value?.ToString() ?? "";
                    Maasİsim = selectedRow.Cells["Ad"].Value?.ToString() ?? "";
                    MaasSoyad = selectedRow.Cells["Soyad"].Value?.ToString() ?? "";
                    Maasisimvesoyad = Maasİsim + " " + MaasSoyad;
                }
            }
            catch (Exception ex) { Hata.Hatalogla(ex.Message, 0); }
        }
        // Özellikler için değişkenler
        private int ozellikler1 = 0; // Geldi
        private int ozellikler2 = 0; // Gelmedi
        private int ozellikler3 = 0; // İzinli
        private int ozellikler4 = 0; // Raporlu
        private int ozellikler5 = 0; // Yarım Gün
        private int ozellikler6 = 0; // Geç Kaldı
        private int ozellikler7 = 0; // Tatil
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            MaasHesapla(1); // Aylık
        }
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            MaasHesapla(2); // Haftalık
        }
        private void MaasHesapla(int hesaplamaTipi)
        {
            if (string.IsNullOrEmpty(guna2TCTxtbox.Text))
            {
                MessageBox.Show("Lütfen TC numarası giriniz!");
                return;
            }

            if (guna2DateTimePicker4.Value == null)
            {
                MessageBox.Show("Lütfen bir tarih seçiniz!");
                return;
            }

            try
            {
                OzellikleriSifirla();
                PersonelVerileriniIsle(hesaplamaTipi);
                HesaplamaYap();
                SonucFormunuGoster(hesaplamaTipi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}");
            }
        }
        private void OzellikleriSifirla()
        {
            ozellikler1 = 0;
            ozellikler2 = 0;
            ozellikler3 = 0;
            ozellikler4 = 0;
            ozellikler5 = 0;
            ozellikler6 = 0;
            ozellikler7 = 0;
            toplamFiyat = 0;
        }

        private void PersonelVerileriniIsle(int hesaplamaTipi)
        {
            DateTime secilenTarih = guna2DateTimePicker4.Value;
            string tc = guna2TCTxtbox.Text;

            DateTime baslangicTarihi, bitisTarihi;

            if (hesaplamaTipi == 1) // Aylık
            {
                int yil = secilenTarih.Year;
                int ay = secilenTarih.Month;
                baslangicTarihi = new DateTime(yil, ay, 1);
                bitisTarihi = new DateTime(yil, ay, DateTime.DaysInMonth(yil, ay));
            }
            else // Haftalık
            {
                // Seçilen tarihin haftasının başlangıcını bul (Pazartesi)
                int gunFarki = (int)secilenTarih.DayOfWeek - (int)DayOfWeek.Monday;
                if (gunFarki < 0) gunFarki += 7;
                baslangicTarihi = secilenTarih.AddDays(-gunFarki);
                bitisTarihi = baslangicTarihi.AddDays(6); // Pazar
            }

            using (MySqlConnection connection = new MySqlConnection(personelConnectionString))
            {
                connection.Open();

                DateTime currentDate = baslangicTarihi;
                while (currentDate <= bitisTarihi)
                {
                    string tableName = $"personel_{currentDate:yyyyMMdd}";

                    // Tablo var mı kontrol et
                    if (TabloVarMi(connection, tableName))
                    {
                        string query = $"SELECT Durum FROM {tableName} WHERE TC = @TC";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@TC", tc);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string durum = reader["Durum"].ToString();
                                    OzellikleriGuncelle(durum);
                                }
                            }
                        }
                    }
                    currentDate = currentDate.AddDays(1);
                }
            }
        }

        private bool TabloVarMi(MySqlConnection connection, string tableName)
        {
            string query = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = @DatabaseName AND table_name = @TableName";

            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@DatabaseName", "PersonelTakipSistemi,297,629,2373");
                command.Parameters.AddWithValue("@TableName", tableName);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        private void OzellikleriGuncelle(string durum)
        {
            switch (durum)
            {
                case "Geldi":
                    ozellikler1++;
                    break;
                case "Gelmedi":
                    ozellikler2++;
                    break;
                case "İzinli":
                    ozellikler3++;
                    break;
                case "Raporlu":
                    ozellikler4++;
                    break;
                case "Yarım Gün":
                    ozellikler5++;
                    break;
                case "Geç kaldı":
                    ozellikler6++;
                    break;
                case "Tatil":
                    ozellikler7++;
                    break;
            }
        }
        decimal toplamFiyat = 0;
        private void HesaplamaYap()
        {
            toplamFiyat = 0;

            // Geldi hesaplama
            if (guna2CheckBox1.Checked && decimal.TryParse(guna2GeldiTxtbox.Text, out decimal geldiFiyat))
            {
                decimal geldiToplam = ozellikler1 * geldiFiyat;
                toplamFiyat += geldiToplam;
            }

            // Gelmedi hesaplama
            if (guna2CheckBox2.Checked && decimal.TryParse(guna2GelmediTxtbox.Text, out decimal gelmediFiyat))
            {
                decimal gelmediToplam = ozellikler2 * gelmediFiyat;
                toplamFiyat += gelmediToplam;
            }

            // İzinli hesaplama
            if (guna2CheckBox3.Checked && decimal.TryParse(guna2İzinliTxtbox.Text, out decimal izinliFiyat))
            {
                decimal izinliToplam = ozellikler3 * izinliFiyat;
                toplamFiyat += izinliToplam;
            }

            // Raporlu hesaplama
            if (guna2CheckBox4.Checked && decimal.TryParse(guna2RaporluTxtbox.Text, out decimal raporluFiyat))
            {
                decimal raporluToplam = ozellikler4 * raporluFiyat;
                toplamFiyat += raporluToplam;
            }

            // Yarım Gün hesaplama
            if (guna2CheckBox5.Checked && decimal.TryParse(guna2YarımGünTxtbox.Text, out decimal yarimGunFiyat))
            {
                decimal yarimGunToplam = ozellikler5 * yarimGunFiyat;
                toplamFiyat += yarimGunToplam;
            }

            // Geç Kaldı hesaplama
            if (guna2CheckBox6.Checked && decimal.TryParse(guna2GeçKaldıTxtbox.Text, out decimal gecKaldiFiyat))
            {
                decimal gecKaldiToplam = ozellikler6 * gecKaldiFiyat;
                toplamFiyat += gecKaldiToplam;
            }

            // Tatil hesaplama
            if (guna2CheckBox7.Checked && decimal.TryParse(guna2TatilTxtbox.Text, out decimal tatilFiyat))
            {
                decimal tatilToplam = ozellikler7 * tatilFiyat;
                toplamFiyat += tatilToplam;
            }

            guna2HtmlLabel13.Text = $"Toplam: {toplamFiyat:C2}";
        }

        private void SonucFormunuGoster(int hesaplamaTipi)
        {
            string periyot = hesaplamaTipi == 1 ? "Aylık" : "Haftalık";

            SonucForm sonucForm = new SonucForm(
                ozellikler1, ozellikler2, ozellikler3, ozellikler4,
                ozellikler5, ozellikler6, ozellikler7,
                guna2GeldiTxtbox.Text, guna2GelmediTxtbox.Text,
                guna2İzinliTxtbox.Text, guna2RaporluTxtbox.Text,
                guna2YarımGünTxtbox.Text, guna2GeçKaldıTxtbox.Text,
                guna2TatilTxtbox.Text,
                guna2CheckBox1.Checked, guna2CheckBox2.Checked,
                guna2CheckBox3.Checked, guna2CheckBox4.Checked,
                guna2CheckBox5.Checked, guna2CheckBox6.Checked,
                guna2CheckBox7.Checked, Maasisimvesoyad,
                periyot
            );
            sonucForm.Show();
        }

        private Panel mainPanel;
        private GroupBox groupBoxbugunraporu;

        private void BugunkuDurumlariYukle()
        {
            try
            {
                KontrolleriTemizle();
                string bugununTablosu = "personel_" + DateTime.Now.ToString("yyyyMMdd");

                using (MySqlConnection connection = new MySqlConnection(personelConnectionString))
                {
                    connection.Open();

                    // Tablo var mı kontrol et
                    if (!TabloVarMi2(connection, bugununTablosu))
                    {
                        MessageBox.Show($"Bugünün tablosu ({bugununTablosu}) bulunamadı!");
                        return;
                    }

                    string query = $"SELECT TC, Ad, Soyad, Telefon, Durum FROM {bugununTablosu} WHERE Durum IN ('Gelmedi', 'İzinli', 'Raporlu', 'Tatil') ORDER BY Durum, Ad, Soyad";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        GroupBoxOlustur(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}");
            }
        }

        private void KontrolleriTemizle()
        {
            // Önceki kontrolleri temizle
            if (mainPanel != null)
            {
                if (GününRaporu.Controls.Contains(mainPanel))
                {
                    GününRaporu.Controls.Remove(mainPanel);
                }
                mainPanel.Dispose();
                mainPanel = null;
            }

            if (groupBoxbugunraporu != null)
            {
                groupBoxbugunraporu.Dispose();
                groupBoxbugunraporu = null;
            }

            // GC çağır
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        private bool TabloVarMi2(MySqlConnection connection, string tableName)
        {
            string query = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'personeltakipsistemi,297,629,2373' AND table_name = @TableName";

            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TableName", tableName);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        private void GroupBoxOlustur(MySqlDataReader reader)
        {
            // Durum sayacı
            int gelmediSayisi = 0;
            int izinliSayisi = 0;
            int raporluSayisi = 0;
            int tatilSayisi = 0;

            // DataReader'ı liste olarak işle
            var bugunkupersoneller = new System.Collections.Generic.List<bugunkupersonel>();
            while (reader.Read())
            {
                var personel = new bugunkupersonel
                {
                    TC = reader["TC"].ToString(),
                    Ad = reader["Ad"].ToString(),
                    Soyad = reader["Soyad"].ToString(),
                    Telefon = reader["Telefon"].ToString(),
                    Durum = reader["Durum"].ToString()
                };

                bugunkupersoneller.Add(personel);

                // Durumları say
                switch (personel.Durum)
                {
                    case "Gelmedi":
                        gelmediSayisi++;
                        break;
                    case "İzinli":
                        izinliSayisi++;
                        break;
                    case "Raporlu":
                        raporluSayisi++;
                        break;
                    case "Tatil":
                        tatilSayisi++;
                        break;
                }
            }

            // Reader'ı kapat
            reader.Close();

            // Ana panel oluştur
            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.AutoScroll = true;
            mainPanel.Name = "mainPanelBugun";
            GününRaporu.Controls.Add(mainPanel);

            // GroupBox oluştur - güncellenmiş başlık
            groupBoxbugunraporu = new GroupBox();
            groupBoxbugunraporu.Text = $"Bugünün Yoklaması - {DateTime.Now:dd.MM.yyyy} | {gelmediSayisi} kişi gelmedi | Tatil({tatilSayisi}) İzin({izinliSayisi}) Rapor({raporluSayisi})";
            groupBoxbugunraporu.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            groupBoxbugunraporu.Name = "groupBoxbugunraporu";

            // GroupBox boyut ve konum ayarları
            int formGenislik = GününRaporu.ClientSize.Width;
            int formYukseklik = GününRaporu.ClientSize.Height;

            groupBoxbugunraporu.Left = 10;    // Sol kenardan 10px
            groupBoxbugunraporu.Top = 10;     // Üst kenardan 10px
            groupBoxbugunraporu.Width = formGenislik - 20;  // Sağ kenardan 10px
            groupBoxbugunraporu.Height = formYukseklik - 20; // Alt kenardan 10px

            mainPanel.Controls.Add(groupBoxbugunraporu);

            // İçerik paneli
            Panel contentPanel = new Panel();
            contentPanel.Location = new Point(10, 25);
            contentPanel.Width = groupBoxbugunraporu.Width - 20;
            contentPanel.Height = groupBoxbugunraporu.Height - 40;
            contentPanel.AutoScroll = true;
            contentPanel.Name = "contentPanelBugun";
            groupBoxbugunraporu.Controls.Add(contentPanel);

            int yPosition = 10;
            int satirYuksekligi = 30;

            // Durum renkleri
            var durumRenkleri = new System.Collections.Generic.Dictionary<string, Color>
    {
        { "Gelmedi", Color.LightCoral },
        { "İzinli", Color.LightBlue },
        { "Raporlu", Color.Cyan },
        { "Tatil", Color.Yellow }
    };

            bool kayitVar = bugunkupersoneller.Count > 0;

            foreach (var personel in bugunkupersoneller)
            {
                // Personel bilgisi paneli
                Panel personelPanel = new Panel();
                personelPanel.Location = new Point(10, yPosition);
                personelPanel.Width = contentPanel.Width - 30;
                personelPanel.Height = satirYuksekligi;
                personelPanel.BorderStyle = BorderStyle.FixedSingle;

                // Duruma göre renk ayarla
                if (durumRenkleri.ContainsKey(personel.Durum))
                {
                    personelPanel.BackColor = durumRenkleri[personel.Durum];
                }

                // TC Label
                Label lblTC = new Label();
                lblTC.Text = personel.TC;
                lblTC.Location = new Point(5, 8);
                lblTC.Width = 120;
                lblTC.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Regular);
                personelPanel.Controls.Add(lblTC);

                // Ad Soyad Label
                Label lblAdSoyad = new Label();
                lblAdSoyad.Text = $"{personel.Ad} {personel.Soyad}";
                lblAdSoyad.Location = new Point(130, 8);
                lblAdSoyad.Width = 200;
                lblAdSoyad.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
                personelPanel.Controls.Add(lblAdSoyad);

                // Telefon Label
                Label lblTelefon = new Label();
                lblTelefon.Text = personel.Telefon;
                lblTelefon.Location = new Point(340, 8);
                lblTelefon.Width = 150;
                lblTelefon.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Regular);
                personelPanel.Controls.Add(lblTelefon);

                // Durum Label - sayıları göster
                string durumText = personel.Durum;
                Label lblDurum = new Label();
                lblDurum.Text = durumText;
                lblDurum.Location = new Point(500, 8);
                lblDurum.Width = 100;
                lblDurum.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);

                // Duruma göre yazı rengi
                if (personel.Durum == "Gelmedi")
                {
                    lblDurum.ForeColor = Color.Red;
                }
                else if (personel.Durum == "Tatil")
                {
                    lblDurum.ForeColor = Color.DarkBlue;
                }
                else
                {
                    lblDurum.ForeColor = Color.DarkGreen;
                }

                lblDurum.TextAlign = ContentAlignment.MiddleCenter;
                personelPanel.Controls.Add(lblDurum);

                contentPanel.Controls.Add(personelPanel);
                yPosition += satirYuksekligi + 5;
            }

            // Eğer hiç kayıt yoksa
            if (!kayitVar)
            {
                Label lblBos = new Label();
                lblBos.Text = "Bugün okula gelmeyen, izinli, raporlu veya tatilde olan personel bulunmamaktadır.";
                lblBos.Location = new Point(10, 20);
                lblBos.Width = contentPanel.Width - 20;
                lblBos.Height = 30;
                lblBos.TextAlign = ContentAlignment.MiddleCenter;
                lblBos.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Italic);
                lblBos.ForeColor = Color.Green;
                contentPanel.Controls.Add(lblBos);
            }
            else
            {
                // Durum renkleri açıklaması
                Label lblAciklama = new Label();
                lblAciklama.Text = $"Renk Açıklaması - Toplam: {bugunkupersoneller.Count} kişi";
                lblAciklama.Location = new Point(10, yPosition + 10);
                lblAciklama.Width = contentPanel.Width - 20;
                lblAciklama.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
                contentPanel.Controls.Add(lblAciklama);

                yPosition += 30;

                // Renk açıklamaları
                int xPozisyon = 10;
                foreach (var durum in durumRenkleri)
                {
                    Panel renkPanel = new Panel();
                    renkPanel.Size = new Size(15, 15);
                    renkPanel.Location = new Point(xPozisyon, yPosition + 10);
                    renkPanel.BackColor = durum.Value;
                    renkPanel.BorderStyle = BorderStyle.FixedSingle;
                    contentPanel.Controls.Add(renkPanel);

                    // Durum sayılarını göster
                    int sayi = 0;
                    switch (durum.Key)
                    {
                        case "Gelmedi": sayi = gelmediSayisi; break;
                        case "İzinli": sayi = izinliSayisi; break;
                        case "Raporlu": sayi = raporluSayisi; break;
                        case "Tatil": sayi = tatilSayisi; break;
                    }

                    Label renkLabel = new Label();
                    renkLabel.Text = $"{durum.Key}({sayi})";
                    renkLabel.Location = new Point(xPozisyon + 20, yPosition + 10);
                    renkLabel.Width = 80;
                    renkLabel.Font = new Font("Microsoft Sans Serif", 7, FontStyle.Regular);
                    contentPanel.Controls.Add(renkLabel);

                    xPozisyon += 100;
                }
            }
        }

        // Personel sınıfı
        public class bugunkupersonel
        {
            public string TC { get; set; }
            public string Ad { get; set; }
            public string Soyad { get; set; }
            public string Telefon { get; set; }
            public string Durum { get; set; }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_DoubleClick(object sender, EventArgs e)
        {
            siteac("https://github.com/resul-alt?tab=projects");
            //https://web.telegram.org/a/#-4785646043
        }
        public void siteac(string url)
        {
            try
            {
                // URL formatını düzelt
                url = URLFormatla(url);

                // Chrome yolu
                string chromePath = ChromeYoluBul();

                if (!string.IsNullOrEmpty(chromePath))
                {
                    // Chrome'u aç
                    Process.Start(chromePath, url);
                }
                else
                {
                    // Chrome bulunamazsa varsayılan tarayıcıyı kullan
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Site açılamadı: {ex.Message}\n\nURL: {url}");
            }
        }
        // URL formatını düzelt
        private string URLFormatla(string url)
        {
            if (string.IsNullOrEmpty(url))
                return "https://www.google.com";

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                return "https://" + url;
            }

            return url;
        }

        // Chrome yolunu bul
        private string ChromeYoluBul()
        {
            string[] possiblePaths = {
                @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + @"\Google\Chrome\Application\chrome.exe"
            };

            foreach (string path in possiblePaths)
            {
                if (System.IO.File.Exists(path))
                    return path;
            }

            return null;
        }

        // Örnek kullanımlar
        private void TestSiteleri()
        {
            siteac("www.google.com");
            siteac("https://www.youtube.com");
            siteac("github.com");
            siteac("stackoverflow.com");
        }

        private void guna2CirclePictureBox2_DoubleClick(object sender, EventArgs e)
        {
            siteac("https://web.telegram.org/a/#-4785646043");
            //https://web.telegram.org/a/#-4785646043
        }

        private void guna2CirclePictureBox3_DoubleClick(object sender, EventArgs e)
        {
            siteac("https://www.linkedin.com/in/res%C3%BCl-undefined-58b211360/");
        }

        private void guna2CirclePictureBox1_DoubleClick(object sender, EventArgs e)
        {
            siteac("https://www.youtube.com/results?search_query=Personel+Takip+sistemi+Fragman");
        }
    }
}