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
    public partial class Antrenor : Form
    {
        public Antrenor()
        {
            InitializeComponent();
        }

        FitnessDBEntities con = new FitnessDBEntities();


        public void antrenorListele()
        {
            //dataGridView1.DataSource = con.Antrenorlers.ToList();
            //dataGridView1.Visible = true;

            dataGridView1.DataSource = con.Antrenorlers.Select(x => new {
                x.AntrenorID,
                x.AntrenorAdi,
                x.AntrenorSoyadi,
                x.AntrenorYas,
                x.SalonID,
                SalonAdi = x.Salonlar.SalonAdi
            }).ToList();

            dataGridView1.Visible = true;
        }

        public void FormuTemizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox1.Tag = null;

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0; // İlk salonu varsayılan seçer
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            antrenorListele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Antrenorler antrenorler = new Antrenorler();
            antrenorler.AntrenorAdi = textBox1.Text;
            antrenorler.AntrenorSoyadi = textBox2.Text;
            antrenorler.AntrenorYas= Convert.ToInt32(textBox3.Text);

            if (comboBox1.SelectedValue != null)
            {
                antrenorler.SalonID = Convert.ToInt32(comboBox1.SelectedValue);
            }

            con.Antrenorlers.Add(antrenorler);
            con.SaveChanges();
            antrenorListele();
            FormuTemizle();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int antrenorNo = Convert.ToInt32(textBox1.Tag);

            var guncelle = con.Antrenorlers.Where(x=>x.AntrenorID == antrenorNo).FirstOrDefault();
            guncelle.AntrenorAdi = textBox1.Text.Trim();
            guncelle.AntrenorSoyadi= textBox2.Text.Trim();
            guncelle.AntrenorYas = Convert.ToInt32(textBox3.Text);
            guncelle.SalonID = Convert.ToInt32(comboBox1.SelectedValue);

            con.SaveChanges();
            antrenorListele();
            FormuTemizle();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            textBox1.Tag = row.Cells["AntrenorID"].Value.ToString();
            textBox1.Text = row.Cells["AntrenorAdi"].Value.ToString();
            textBox2.Text = row.Cells["AntrenorSoyadi"].Value.ToString();
            textBox3.Text = row.Cells["AntrenorYas"].Value.ToString();
            comboBox1.SelectedValue = row.Cells["SalonID"].Value;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int antrenorNo = Convert.ToInt32(textBox1.Tag);

            var sil = con.Antrenorlers.Where(x => x.AntrenorID == antrenorNo).FirstOrDefault();
            con.Antrenorlers.Remove(sil);
            con.SaveChanges();
            antrenorListele();
            FormuTemizle();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            //dataGridView1.DataSource = con.Antrenorlers.Where(x=>x.AntrenorAdi.ToLower().Contains(textBox4.Text)).ToList();

            string aranan = textBox4.Text.ToLower(); // ← Arama için ayrı bir textBox olmalı
            dataGridView1.DataSource = con.Antrenorlers
                .Where(x => x.AntrenorAdi.ToLower().Contains(aranan))
                .Select(x => new {
                    x.AntrenorID,
                    x.AntrenorAdi,
                    x.AntrenorSoyadi,
                    x.AntrenorYas,
                    x.SalonID,
                    SalonAdi = x.Salonlar.SalonAdi
                }).ToList();
        }

        private void Antrenor_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            var salonListesi = con.Salonlars.ToList();
            
            comboBox1.DataSource = salonListesi;
            comboBox1.DisplayMember = "SalonAdi";  // Ekranda görünecek olan sütun
            comboBox1.ValueMember = "SalonID";
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AnaEkran ana = new AnaEkran();
            ana.Show();
            this.Hide();
        }
    }
}
