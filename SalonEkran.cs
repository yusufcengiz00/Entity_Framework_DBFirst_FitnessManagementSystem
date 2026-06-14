using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FitnessDB
{
    public partial class SalonEkran : Form
    {
        public SalonEkran()
        {
            InitializeComponent();
        }

        FitnessDBEntities con = new FitnessDBEntities();

        // KODU BOZMADAN EKLEDİĞİMİZ TEMİZLEME FONKSİYONU
        public void FormuTemizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear(); 
            textBox1.Tag = null; 
        }

        public void salonListele()
        {
            dataGridView1.DataSource = con.Salonlars.Select(x => new {
                x.SalonID,
                x.SalonAdi,
                x.SalonAdresi,
                x.SalonTel,
                x.SalonFiyat,
            }).ToList();

            dataGridView1.Visible = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            salonListele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Salonlar salonlar = new Salonlar();
            salonlar.SalonAdi = textBox1.Text;
            salonlar.SalonAdresi = textBox2.Text;
            salonlar.SalonTel = textBox3.Text;
            salonlar.SalonFiyat = Convert.ToInt32(textBox4.Text);

            con.Salonlars.Add(salonlar);
            con.SaveChanges();
            salonListele();

            FormuTemizle();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Başlık satırına tıklanınca hata vermemesi için koruma
            {
                DataGridViewRow row = dataGridView1.CurrentRow;
                if (row != null && row.Cells["SalonID"].Value != null)
                {
                    textBox1.Tag = row.Cells["SalonID"].Value.ToString();
                    textBox1.Text = row.Cells["SalonAdi"].Value?.ToString();
                    textBox2.Text = row.Cells["SalonAdresi"].Value?.ToString();
                    textBox3.Text = row.Cells["SalonTel"].Value?.ToString();
                    textBox4.Text = row.Cells["SalonFiyat"].Value?.ToString();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Tag == null)
            {
                MessageBox.Show("Lütfen önce tablodan salon seçiniz!");
                return;
            }
            int salonNo = Convert.ToInt32(textBox1.Tag);

            var guncelle = con.Salonlars.Where(x => x.SalonID == salonNo).FirstOrDefault();
            if (guncelle != null)
            {
                guncelle.SalonAdi = textBox1.Text.Trim();
                guncelle.SalonAdresi = textBox2.Text.Trim();
                guncelle.SalonTel = textBox3.Text.Trim();
                guncelle.SalonFiyat = Convert.ToInt32(textBox4.Text);

                con.SaveChanges();
                salonListele();

                FormuTemizle(); 
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Tag == null)
            {
                MessageBox.Show("Lütfen önce tablodan salon seçiniz!");
                return;
            }
            int salonNo = Convert.ToInt32(textBox1.Tag);

            var sil = con.Salonlars.Where(x => x.SalonID == salonNo).FirstOrDefault();
            if (sil != null)
            {
                con.Salonlars.Remove(sil);
                con.SaveChanges();
                salonListele();

                FormuTemizle();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string aranan = textBox5.Text.ToLower();

            // Sadece ilgili alanları gösterecek şekilde düzeltildi (Hata vermemesi için)
            dataGridView1.DataSource = con.Salonlars
                .Where(x => x.SalonAdi.ToLower().Contains(aranan))
                .Select(x => new {
                    x.SalonID,
                    x.SalonAdi,
                    x.SalonAdresi,
                    x.SalonTel,
                    x.SalonFiyat,
                }).ToList();

            dataGridView1.Visible = true;
        }

        private void SalonEkran_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AnaEkran ana = new AnaEkran();
            ana.Show();
            this.Hide();
        }
    }
}