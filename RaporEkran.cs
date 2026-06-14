using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FitnessDB
{
    public partial class RaporEkran : Form
    {
        public RaporEkran()
        {
            InitializeComponent();
        }
        FitnessDBEntities con = new FitnessDBEntities();
        private void RaporEkran_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AnaEkran anaEkran = new AnaEkran();
            anaEkran.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Sadece SupplementAdi ve SupplementFiyati sütunlarını seçerek listeliyoruz
            var result = from sup in con.Supplementlers
                         where sup.SupplementFiyati > 500
                         select new
                         {
                             UrunAdi = sup.SupplementAdi,
                             Fiyati = sup.SupplementFiyati
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var result = from uye in con.Uyelers
                         orderby uye.UyeBoy descending
                         select new
                         {
                             UyeAdi = uye.UyeAdi,
                             UyeSoyadi = uye.UyeSoyadi,
                             Boy = uye.UyeBoy
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Supplementleri Salon Adına göre gruplar ve o salondaki toplam ürün stoğunu toplar
            var result = from sup in con.Supplementlers
                         group sup by sup.Salonlar.SalonAdi into g
                         select new
                         {
                             SalonAdi = g.Key,
                             ToplamUrunStogu = g.Sum(x => x.SupplementStok)
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Sadece görmeyi istediğimiz sütunları seçerek listeliyoruz
            var result = from ant in con.Antrenorlers
                         select new
                         {
                             Ad = ant.AntrenorAdi,
                             Soyad = ant.AntrenorSoyadi,
                             Yas = ant.AntrenorYas
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Yaşı 30'dan küçük antrenörleri bulur ve küçükten büyüğe sıralar
            var result = from ant in con.Antrenorlers
                         where ant.AntrenorYas < 30
                         orderby ant.AntrenorYas ascending
                         select new
                         {
                             Antrenor = ant.AntrenorAdi + " " + ant.AntrenorSoyadi,
                             Yasi = ant.AntrenorYas
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Önce en yüksek fiyatı buluyoruz
            var enYuksekFiyat = con.Supplementlers.Max(x => x.SupplementFiyati);

            // Sonra o fiyata sahip ürünü ve salon adını seçiyoruz
            var result = from sup in con.Supplementlers
                         where sup.SupplementFiyati == enYuksekFiyat
                         select new
                         {
                             EnPahaliUrun = sup.SupplementAdi,
                             Fiyati = sup.SupplementFiyati,
                             SatildigiSalon = sup.Salonlar.SalonAdi
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Kilo verisine göre anlık durum analizi yapar
            var result = from uye in con.Uyelers
                         select new
                         {
                             Uye = uye.UyeAdi + " " + uye.UyeSoyadi,
                             Kilo = uye.UyeKilo,
                             // Eğer kilosu 90'dan büyükse 'Kritik', değilse 'Normal' yazdırır
                             Durum = uye.UyeKilo > 90 ? "Kritik / Takip Edilmeli" : "Normal"
                         };

            dataGridView1.DataSource = result.ToList();
            dataGridView1.Visible = true;
        }
    }
}
