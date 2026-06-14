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
    public partial class UyeEkran : Form
    {
        public UyeEkran()
        {
            InitializeComponent();
        }

        FitnessDBEntities con = new FitnessDBEntities();
        public void FormuTemizle()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox1.Tag = null;

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        public void uyeListele()
        {
            dataGridView1.DataSource = con.Uyelers.Select(x => new {
                x.UyeID,
                x.UyeAdi,
                x.UyeSoyadi,
                x.UyeKullaniciAdi,
                x.UyeSifre,
                x.UyeBoy,
                x.UyeKilo,
                x.SalonID,
                SalonAdi = x.Salonlar.SalonAdi
            }).ToList();

            dataGridView1.Visible = true;
        }

        private void UyeEkran_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            comboBox1.DataSource = con.Salonlars.ToList();
            comboBox1.DisplayMember = "SalonAdi";
            comboBox1.ValueMember = "SalonID";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            uyeListele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Uyeler uyeler = new Uyeler();
            uyeler.UyeAdi = textBox1.Text;
            uyeler.UyeSoyadi = textBox2.Text;
            uyeler.UyeKullaniciAdi = textBox3.Text;
            uyeler.UyeSifre = textBox4.Text;
            uyeler.UyeBoy = Convert.ToInt32(textBox5.Text);
            uyeler.UyeKilo = Convert.ToInt32(textBox6.Text);

            if (comboBox1.SelectedValue != null)
            {
                uyeler.SalonID = Convert.ToInt32(comboBox1.SelectedValue);
            }

            con.Uyelers.Add(uyeler);
            con.SaveChanges();
            uyeListele();

            FormuTemizle();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Tag == null)
            {
                MessageBox.Show("Lütfen önce tablodan bir üye seçiniz!");
                return;
            }

            int uyeID = Convert.ToInt32(textBox1.Tag);

            var guncelle = con.Uyelers.Where(x => x.UyeID == uyeID).FirstOrDefault();
            if (guncelle != null)
            {
                guncelle.UyeAdi = textBox1.Text.Trim();
                guncelle.UyeSoyadi = textBox2.Text.Trim();
                guncelle.UyeKullaniciAdi = textBox3.Text.Trim();
                guncelle.UyeSifre = textBox4.Text.Trim();
                guncelle.UyeBoy = Convert.ToInt32(textBox5.Text.Trim());
                guncelle.UyeKilo = Convert.ToInt32(textBox6.Text.Trim());
                guncelle.SalonID = Convert.ToInt32(comboBox1.SelectedValue);

                con.SaveChanges();
                uyeListele();

                FormuTemizle();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.CurrentRow;
                if (row != null && row.Cells["UyeID"].Value != null)
                {
                    textBox1.Tag = row.Cells["UyeID"].Value.ToString();
                    textBox1.Text = row.Cells["UyeAdi"].Value.ToString();
                    textBox2.Text = row.Cells["UyeSoyadi"].Value.ToString();
                    textBox3.Text = row.Cells["UyeKullaniciAdi"].Value.ToString();
                    textBox4.Text = row.Cells["UyeSifre"].Value.ToString();
                    textBox5.Text = row.Cells["UyeBoy"].Value.ToString();
                    textBox6.Text = row.Cells["UyeKilo"].Value.ToString();
                    comboBox1.SelectedValue = row.Cells["SalonID"].Value;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Tag == null)
            {
                MessageBox.Show("Lütfen önce tablodan bir üye seçiniz!");
                return;
            }

            int uyeNo = Convert.ToInt32(textBox1.Tag);

            var sil = con.Uyelers.Where(x => x.UyeID == uyeNo).FirstOrDefault();
            if (sil != null)
            {
                con.Uyelers.Remove(sil);
                con.SaveChanges();
                uyeListele();

                FormuTemizle();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string aranan = textBox7.Text.ToLower();
            dataGridView1.DataSource = con.Uyelers
                .Where(x => x.UyeAdi.ToLower().Contains(aranan))
                .Select(x => new {
                    x.UyeID,
                    x.UyeAdi,
                    x.UyeSoyadi,
                    x.UyeKullaniciAdi,
                    x.UyeSifre,
                    x.UyeBoy,
                    x.UyeKilo,
                    x.SalonID,
                    SalonAdi = x.Salonlar.SalonAdi
                }).ToList();

            dataGridView1.Visible = true;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AnaEkran ana = new AnaEkran();
            ana.Show();
            this.Hide();
        }
    }
}