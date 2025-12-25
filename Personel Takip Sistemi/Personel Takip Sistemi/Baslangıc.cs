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
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using MySql.Data.MySqlClient;
using System.IO;

namespace Personel_Takip_Sistemi_Resül_Can_Baran_2025
{
    public partial class Baslangıc : Form
    {

        private string mysqlConnectionString = "Server=localhost;Database=mysql;Uid=root;Pwd=;SslMode=none;";
        private string personelConnectionString = "Server=localhost;Database=PersonelTakipSistemi,297,629,2373;Uid=root;Pwd=;SslMode=none;";
        HataLogla Hata = new HataLogla();
        private LibVLC _libVLC;
        private MediaPlayer _videoPlayer;
        private MediaPlayer _audioPlayer;

        public Baslangıc()
        {
            try
            {
                InitializeComponent();
                iconayarla();
                this.DoubleBuffered = true;
                FormunTasarımı();
                Core.Initialize();
                SetupVideoAndAudio();
            }
            catch (Exception ex) { Hata.Hatalogla(ex.StackTrace, 0); }
        }
        private void iconayarla()
        {
            // Icon dosya yolunu oluştur
            string dosyaYolu = Path.GetDirectoryName(Application.ExecutablePath);
            string dosya = Path.Combine(dosyaYolu, "Fotograflar","Programın Görseli", "Baslangıc.ico");

            // Dosya var mı kontrol et ve icon'u ayarla
            if (File.Exists(dosya))
            {
                try
                {
                    this.Icon = new Icon(dosya);
                }
                catch (Exception ex)
                {
                }
            }
        }
        private void SetupVideoAndAudio()
        {
            try
            {
                // VIDEO PLAYER
                _libVLC = new LibVLC("--input-repeat=65535");
                _videoPlayer = new MediaPlayer(_libVLC);

                var videoView = new VideoView();
                videoView.Dock = DockStyle.Fill;
                videoView.MediaPlayer = _videoPlayer;

                this.Controls.Add(videoView);
                videoView.SendToBack();

                string dosyayolu = Path.GetDirectoryName(Application.ExecutablePath);
                string videoPath = Path.Combine(dosyayolu, "Videolar", "Baslangıc", "video.mp4");

                if (File.Exists(videoPath))
                {
                    var videoMedia = new Media(_libVLC, videoPath);
                    _videoPlayer.Media = videoMedia;
                    _videoPlayer.Mute = true;
                    _videoPlayer.Play();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"VLC yüklenirken hata: {ex.Message}");
            }
        }

        private async void FormunTasarımı()
        {
            try
            {
                this.Size = new Size(1000, 575);
                this.StartPosition = FormStartPosition.CenterScreen;
            }
            catch (Exception ex) { Hata.Hatalogla(ex.StackTrace, 0); }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                _videoPlayer?.Dispose();
                base.OnFormClosing(e);
            }
            catch (Exception ex) { Hata.Hatalogla(ex.StackTrace, 0); }
        }

        private async void Baslangıc_Load(object sender, EventArgs e)
        {
            await Task.Delay(3000);
            döngü();
        }

        private async void döngü()
        {
            try
            {
                // Önce XAMPP MySQL'ini kontrol et ve başlat
                bool mysqlStarted = await FindAndStartXAMPP();

                if (mysqlStarted)
                {
                    await SetupDatabaseAndTables();
                }
                else
                {
                    DialogResult result = MessageBox.Show(
                        "MySQL servisi başlatılamadı. Lütfen XAMPP Control Panel'den manuel olarak başlatın ve ardından Tamam butonuna basın.",
                        "Hata", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

                    if (result == DialogResult.OK)
                    {
                        if (await IsXAMPPMySQLRunning())
                        {
                            await SetupDatabaseAndTables();
                        }
                        else
                        {
                            DialogResult cevap = MessageBox.Show("MySQL hala çalışmıyor. Tekrar denemek ister misiniz?",
                                      "Hata", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                            if (cevap == DialogResult.Yes)
                            {
                                döngü();
                            }
                            else
                            {
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.StackTrace, 0);
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private async Task<bool> FindAndStartXAMPP()
        {
            try
            {
                // Önce diğer MySQL process'lerini kapat
                await KillNonXAMPPMySQLProcesses();

                if (await IsXAMPPMySQLRunning())
                {
                    return true;
                }

                string xamppExePath = FindXAMPPExecutable();
                if (!string.IsNullOrEmpty(xamppExePath) && File.Exists(xamppExePath))
                {
                    string xamppDir = Path.GetDirectoryName(xamppExePath);
                    string xamppStartPath = Path.Combine(xamppDir, "xampp_start.exe");

                    if (File.Exists(xamppStartPath))
                    {
                        ProcessStartInfo startInfo = new ProcessStartInfo
                        {
                            FileName = xamppStartPath,
                            UseShellExecute = true,
                            WindowStyle = ProcessWindowStyle.Hidden,
                            CreateNoWindow = true
                        };

                        using (Process process = Process.Start(startInfo))
                        {
                            await process.WaitForExitAsync();
                        }

                        // MySQL'in başlamasını bekle
                        for (int i = 0; i < 10; i++) // 20 saniye bekle
                        {
                            await Task.Delay(2000);
                            if (await IsXAMPPMySQLRunning())
                            {
                                return true;
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show($"xampp_start.exe bulunamadı: {xamppStartPath}\nLütfen XAMPP'ı manuel olarak başlatın.",
                                      "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("XAMPP Control Panel bulunamadı. Lütfen XAMPP'ı manuel olarak başlatın.",
                                  "XAMPP Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.StackTrace, 0);
            }
            return false;
        }

        private string FindXAMPPExecutable()
        {
            try
            {
                // C sürücüsünde XAMPP klasörü ara
                foreach (string dir in Directory.GetDirectories(@"C:\", "*xampp*"))
                {
                    string controlExe = Path.Combine(dir, "xampp-control.exe");
                    if (File.Exists(controlExe))
                        return controlExe;
                }

                // Program Files klasörlerinde ara
                string[] programFilesPaths = new string[]
                {
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
                };

                foreach (string programFilesPath in programFilesPaths)
                {
                    if (Directory.Exists(programFilesPath))
                    {
                        foreach (string dir in Directory.GetDirectories(programFilesPath, "*xampp*"))
                        {
                            string controlExe = Path.Combine(dir, "xampp-control.exe");
                            if (File.Exists(controlExe))
                                return controlExe;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.StackTrace, 0);
            }
            return null;
        }

        private async Task<bool> IsXAMPPMySQLRunning()
        {
            try
            {
                // Önce process kontrolü
                var mysqlProcesses = Process.GetProcessesByName("mysqld");
                if (mysqlProcesses.Length == 0)
                    return false;

                // XAMPP MySQL'i mi kontrol et
                foreach (var process in mysqlProcesses)
                {
                    try
                    {
                        string processPath = process.MainModule?.FileName ?? "";
                        if (processPath.ToLower().Contains("xampp"))
                        {
                            // Bağlantı testi yap
                            return await TestMySQLConnection();
                        }
                    }
                    catch
                    {
                        // Process erişim hatası olabilir, diğer process'lere bakmaya devam et
                        continue;
                    }
                }

                // XAMPP MySQL'i bulunamadı, diğer MySQL process'lerini kapat
                await KillNonXAMPPMySQLProcesses();
                return false;
            }
            catch
            {
                return false;
            }
        }

        private async Task<bool> TestMySQLConnection()
        {
            try
            {
                using var connection = new MySqlConnection(mysqlConnectionString);
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private async Task KillNonXAMPPMySQLProcesses()
        {
            try
            {
                var mysqlProcesses = Process.GetProcessesByName("mysqld");

                foreach (var process in mysqlProcesses)
                {
                    try
                    {
                        string processPath = process.MainModule?.FileName ?? "";

                        // Eğer process XAMPP klasöründe değilse, kapat
                        if (!processPath.ToLower().Contains("xampp"))
                        {
                            process.Kill();
                            await process.WaitForExitAsync();
                            await Task.Delay(1000); // Process'in tamamen kapanmasını bekle
                        }
                    }
                    catch
                    {
                        // Process kapatılamazsa devam et
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Hata.Hatalogla($"MySQL process kapatma hatası: {ex.Message}", 0);
            }
        }

        public async Task SetupDatabaseAndTables()
        {
            try
            {
                using var connection = new MySqlConnection(mysqlConnectionString);
                await connection.OpenAsync();

                var dbCheckCmd = new MySqlCommand("SHOW DATABASES LIKE @dbName", connection);
                dbCheckCmd.Parameters.AddWithValue("@dbName", "PersonelTakipSistemi,297,629,2373");

                if (await dbCheckCmd.ExecuteScalarAsync() == null)
                {
                    await new MySqlCommand("CREATE DATABASE `PersonelTakipSistemi,297,629,2373` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;", connection).ExecuteNonQueryAsync();
                }

                using var personelConnection = new MySqlConnection(personelConnectionString);
                await personelConnection.OpenAsync();

                // Tabloları oluştur
                await CreateTables(personelConnection);

                // Varsayılan kullanıcıları ekle
                await InsertDefaultUsers(personelConnection);

                Kod();
            }
            catch (Exception ex)
            {
                Hata.Hatalogla(ex.StackTrace, 0);
                MessageBox.Show($"Veritabanı kurulum hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CreateTables(MySqlConnection connection)
        {
            // HesapGirisi tablosu
            var tableCheckCmd = new MySqlCommand("SHOW TABLES LIKE 'HesapGirisi'", connection);
            if (await tableCheckCmd.ExecuteScalarAsync() == null)
            {
                await new MySqlCommand(@"
                CREATE TABLE HesapGirisi (
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    Ad VARCHAR(50) NOT NULL,
                    Sifre VARCHAR(50) NOT NULL,
                    Yetki VARCHAR(50) NOT NULL
                ) CHARACTER SET utf8mb4", connection).ExecuteNonQueryAsync();
            }

            // PersonelTakip tablosu
            var personelTableCheckCmd = new MySqlCommand("SHOW TABLES LIKE 'PersonelTakip'", connection);
            if (await personelTableCheckCmd.ExecuteScalarAsync() == null)
            {
                await new MySqlCommand(@"
                CREATE TABLE PersonelTakip (
                    ID INT AUTO_INCREMENT PRIMARY KEY,
                    TC VARCHAR(11) NOT NULL UNIQUE,
                    Ad VARCHAR(50) NOT NULL,
                    Soyad VARCHAR(50) NOT NULL,
                    Email VARCHAR(100),
                    Telefon VARCHAR(15),
                    DogumTarihi DATE,
                    IseGirisTarihi DATE,
                    Departman VARCHAR(50),
                    Meslek VARCHAR(50),
                    IBAN VARCHAR(50),
                    Verisi VARCHAR(50)
                ) CHARACTER SET utf8mb4", connection).ExecuteNonQueryAsync();
            }
        }

        private async Task InsertDefaultUsers(MySqlConnection connection)
        {
            var users = new[]
            {
                new { Ad = "Resül", Sifre = "admin", Yetki = "Admin" },
                new { Ad = "Baran", Sifre = "123", Yetki = "Admin" },
                new { Ad = "Kullanıcı", Sifre = "123", Yetki = "Normal" },
                new { Ad = "Can", Sifre = "629", Yetki = "Admin" }
            };

            foreach (var user in users)
            {
                var userCheckCmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM HesapGirisi WHERE Ad = @Ad AND Sifre = @Sifre AND Yetki = @Yetki",
                    connection);
                userCheckCmd.Parameters.AddWithValue("@Ad", user.Ad);
                userCheckCmd.Parameters.AddWithValue("@Sifre", user.Sifre);
                userCheckCmd.Parameters.AddWithValue("@Yetki", user.Yetki);

                if (Convert.ToInt32(await userCheckCmd.ExecuteScalarAsync()) == 0)
                {
                    var insertCmd = new MySqlCommand(
                        "INSERT INTO HesapGirisi (Ad, Sifre, Yetki) VALUES (@Ad, @Sifre, @Yetki)",
                        connection);
                    insertCmd.Parameters.AddWithValue("@Ad", user.Ad);
                    insertCmd.Parameters.AddWithValue("@Sifre", user.Sifre);
                    insertCmd.Parameters.AddWithValue("@Yetki", user.Yetki);
                    await insertCmd.ExecuteNonQueryAsync();
                }
            }
        }

        private void Kod()
        {
            this.Hide();
            HesapGiris Baslat = new HesapGiris();
            Baslat.ShowDialog();
            this.Close();
        }
    }
}