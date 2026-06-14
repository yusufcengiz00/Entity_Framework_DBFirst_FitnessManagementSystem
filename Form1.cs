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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        FitnessDBEntities con = new FitnessDBEntities();

        private bool GirisYap(string kullaniciAdi, string Sifre)
        {
            var sorgu = from x in con.Uyelers
                        where x.UyeKullaniciAdi == kullaniciAdi && x.UyeSifre == Sifre
                        select x;

            if (sorgu.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(GirisYap(textBox1.Text,textBox2.Text))
            {
                AnaEkran anaEkran = new AnaEkran();
                anaEkran.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı Giriş");
            }

            textBox1.Clear();
            textBox2.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            KayıtEkran kayıt = new KayıtEkran();
            kayıt.Show();
            this.Hide();
        }
    }
}
