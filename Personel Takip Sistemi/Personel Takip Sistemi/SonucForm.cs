using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personel_Takip_Sistemi_Resül_Can_Baran_2025
{
    public partial class SonucForm : Form
    {
        public SonucForm(int geldiSayisi, int gelmediSayisi, int izinliSayisi, int raporluSayisi, int yarimGunSayisi, int gecKaldiSayisi, int tatilSayisi, string geldiFiyat, string gelmediFiyat, string izinliFiyat, string raporluFiyat, string yarimGunFiyat, string gecKaldiFiyat, string tatilFiyat, bool geldiChecked, bool gelmediChecked, bool izinliChecked, bool raporluChecked, bool yarimGunChecked, bool gecKaldiChecked, bool tatilChecked, string advesoyad, string periyot)
        {

            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            SonuclariGoster(
                geldiSayisi, gelmediSayisi, izinliSayisi, raporluSayisi,
                yarimGunSayisi, gecKaldiSayisi, tatilSayisi,
                geldiFiyat, gelmediFiyat, izinliFiyat, raporluFiyat,
                yarimGunFiyat, gecKaldiFiyat, tatilFiyat,
                geldiChecked, gelmediChecked, izinliChecked, raporluChecked,
                yarimGunChecked, gecKaldiChecked, tatilChecked,advesoyad,
                periyot
            );
        }

        private void SonucForm_Load(object sender, EventArgs e)
        {

        }
        private void SonuclariGoster(
    int geldiSayisi, int gelmediSayisi, int izinliSayisi, int raporluSayisi,
    int yarimGunSayisi, int gecKaldiSayisi, int tatilSayisi,
    string geldiFiyat, string gelmediFiyat, string izinliFiyat, string raporluFiyat,
    string yarimGunFiyat, string gecKaldiFiyat, string tatilFiyat,
    bool geldiChecked, bool gelmediChecked, bool izinliChecked, bool raporluChecked,
    bool yarimGunChecked, bool gecKaldiChecked, bool tatilChecked,string advesoyad,
    string periyot)
        {
            // Form başlığını periyota göre ayarla
            this.Text = $"{periyot} Maaş Hesaplama Sonuçları";

            decimal toplamFiyat = 0;

            // Geldi bilgileri
            if (geldiChecked && decimal.TryParse(geldiFiyat, out decimal geldiBirimFiyat))
            {
                decimal geldiToplam = geldiSayisi * geldiBirimFiyat;
                toplamFiyat += geldiToplam;
                lblGeldi.Text = $"Geldi: {geldiSayisi} gün × {geldiBirimFiyat:C2} = {geldiToplam:C2}";
            }
            else
            {
                lblGeldi.Text = $"Geldi: {geldiSayisi} gün (Hesaplama dışı)";
            }

            // Gelmedi bilgileri
            if (gelmediChecked && decimal.TryParse(gelmediFiyat, out decimal gelmediBirimFiyat))
            {
                decimal gelmediToplam = gelmediSayisi * gelmediBirimFiyat;
                toplamFiyat += gelmediToplam;
                lblGelmedi.Text = $"Gelmedi: {gelmediSayisi} gün × {gelmediBirimFiyat:C2} = {gelmediToplam:C2}";
            }
            else
            {
                lblGelmedi.Text = $"Gelmedi: {gelmediSayisi} gün (Hesaplama dışı)";
            }

            // İzinli bilgileri
            if (izinliChecked && decimal.TryParse(izinliFiyat, out decimal izinliBirimFiyat))
            {
                decimal izinliToplam = izinliSayisi * izinliBirimFiyat;
                toplamFiyat += izinliToplam;
                lblIzinli.Text = $"İzinli: {izinliSayisi} gün × {izinliBirimFiyat:C2} = {izinliToplam:C2}";
            }
            else
            {
                lblIzinli.Text = $"İzinli: {izinliSayisi} gün (Hesaplama dışı)";
            }

            // Raporlu bilgileri
            if (raporluChecked && decimal.TryParse(raporluFiyat, out decimal raporluBirimFiyat))
            {
                decimal raporluToplam = raporluSayisi * raporluBirimFiyat;
                toplamFiyat += raporluToplam;
                lblRaporlu.Text = $"Raporlu: {raporluSayisi} gün × {raporluBirimFiyat:C2} = {raporluToplam:C2}";
            }
            else
            {
                lblRaporlu.Text = $"Raporlu: {raporluSayisi} gün (Hesaplama dışı)";
            }

            // Yarım Gün bilgileri
            if (yarimGunChecked && decimal.TryParse(yarimGunFiyat, out decimal yarimGunBirimFiyat))
            {
                decimal yarimGunToplam = yarimGunSayisi * yarimGunBirimFiyat;
                toplamFiyat += yarimGunToplam;
                lblYarimGun.Text = $"Yarım Gün: {yarimGunSayisi} gün × {yarimGunBirimFiyat:C2} = {yarimGunToplam:C2}";
            }
            else
            {
                lblYarimGun.Text = $"Yarım Gün: {yarimGunSayisi} gün (Hesaplama dışı)";
            }

            // Geç Kaldı bilgileri
            if (gecKaldiChecked && decimal.TryParse(gecKaldiFiyat, out decimal gecKaldiBirimFiyat))
            {
                decimal gecKaldiToplam = gecKaldiSayisi * gecKaldiBirimFiyat;
                toplamFiyat += gecKaldiToplam;
                lblGecKaldi.Text = $"Geç Kaldı: {gecKaldiSayisi} gün × {gecKaldiBirimFiyat:C2} = {gecKaldiToplam:C2}";
            }
            else
            {
                lblGecKaldi.Text = $"Geç Kaldı: {gecKaldiSayisi} gün (Hesaplama dışı)";
            }

            // Tatil bilgileri
            if (tatilChecked && decimal.TryParse(tatilFiyat, out decimal tatilBirimFiyat))
            {
                decimal tatilToplam = tatilSayisi * tatilBirimFiyat;
                toplamFiyat += tatilToplam;
                lblTatil.Text = $"Tatil: {tatilSayisi} gün × {tatilBirimFiyat:C2} = {tatilToplam:C2}";
            }
            else
            {
                lblTatil.Text = $"Tatil: {tatilSayisi} gün (Hesaplama dışı)";
            }

            // Genel toplam
            lblGenelToplam.Text = $"{periyot.ToUpper()} GENEL TOPLAM: {toplamFiyat:C2}";
            guna2GroupBox1.Text = advesoyad+" adlı kisinin bu "+periyot+" Raporu ";
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
