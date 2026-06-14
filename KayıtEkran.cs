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
    public partial class KayıtEkran : Form
    {
        public KayıtEkran()
        {
            InitializeComponent();
        }
        FitnessDBEntities con = new FitnessDBEntities();

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void KayıtEkran_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = con.Salonlars.ToList();
            comboBox1.DisplayMember = "SalonAdi";
            comboBox1.ValueMember = "SalonID";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
        string.IsNullOrWhiteSpace(textBox4.Text) ||
        string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Zorunlu alanlar boş bırakılamaz!");
                return;
            }

            Uyeler uyeler = new Uyeler();
            uyeler.UyeAdi = textBox1.Text;
            uyeler.UyeSoyadi = textBox2.Text;
            uyeler.UyeKullaniciAdi = textBox4.Text;
            uyeler.UyeSifre = textBox5.Text;
            uyeler.UyeBoy = Convert.ToInt32(textBox6.Text);
            uyeler.UyeKilo = Convert.ToInt32(textBox7.Text);

            if (comboBox1.SelectedValue != null)
                uyeler.SalonID = Convert.ToInt32(comboBox1.SelectedValue);

            con.Uyelers.Add(uyeler);
            con.SaveChanges();

            MessageBox.Show("Kayıt başarılı!");
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
