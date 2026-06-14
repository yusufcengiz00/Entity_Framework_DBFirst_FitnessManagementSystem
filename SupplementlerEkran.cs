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
    public partial class SupplementlerEkran : Form
    {
        public SupplementlerEkran()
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
            textBox1.Tag = null;

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        public void supplementListele()
        {
            dataGridView1.DataSource = con.Supplementlers.Select(x => new {
                x.SupplementID,
                x.SupplementAdi,
                x.SupplementFiyati,
                x.SupplementStok,
                x.SalonID,
                SalonAdi = x.Salonlar.SalonAdi
            }).ToList();
            dataGridView1.Visible = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            supplementListele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Supplementler supplementler = new Supplementler();
            supplementler.SupplementAdi = textBox1.Text;
            supplementler.SupplementFiyati = Convert.ToInt32(textBox2.Text);
            supplementler.SupplementStok = Convert.ToInt32(textBox3.Text);

            if (comboBox1.SelectedValue != null)
            {
                supplementler.SalonID = Convert.ToInt32(comboBox1.SelectedValue);
            }

            con.Supplementlers.Add(supplementler);
            con.SaveChanges();
            supplementListele();

            FormuTemizle();
        }

        private void SupplementlerEkran_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            var salonListesi = con.Salonlars.ToList();

            comboBox1.DataSource = salonListesi;
            comboBox1.DisplayMember = "SalonAdi";
            comboBox1.ValueMember = "SalonID";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.CurrentRow;
                if (row != null && row.Cells["SupplementID"].Value != null)
                {
                    textBox1.Tag = row.Cells["SupplementID"].Value.ToString();
                    textBox1.Text = row.Cells["SupplementAdi"].Value?.ToString();
                    textBox2.Text = row.Cells["SupplementFiyati"].Value?.ToString();
                    textBox3.Text = row.Cells["SupplementStok"].Value?.ToString();

                    comboBox1.SelectedValue = row.Cells["SalonID"].Value;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Tag == null)
            {
                MessageBox.Show("Lütfen önce tablodan bir supplement seçiniz!");
                return;
            }

            int supplementID = Convert.ToInt32(textBox1.Tag);

            var guncelle = con.Supplementlers.Where(x => x.SupplementID == supplementID).FirstOrDefault();
            if (guncelle != null)
            {
                guncelle.SupplementAdi = textBox1.Text;
                guncelle.SupplementFiyati = Convert.ToInt32(textBox2.Text);
                guncelle.SupplementStok = Convert.ToInt32(textBox3.Text);
                guncelle.SalonID = Convert.ToInt32(comboBox1.SelectedValue);

                con.SaveChanges();
                supplementListele();

                FormuTemizle();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Tag == null)
            {
                MessageBox.Show("Lütfen önce tablodan bir supplement seçiniz!");
                return;
            }

            int supplementID = Convert.ToInt32(textBox1.Tag);

            var sil = con.Supplementlers.Where(x => x.SupplementID == supplementID).FirstOrDefault();
            if (sil != null)
            {
                con.Supplementlers.Remove(sil);
                con.SaveChanges();
                supplementListele();

                FormuTemizle();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string aranan = textBox4.Text.ToLower();
            dataGridView1.DataSource = con.Supplementlers
                .Where(x => x.SupplementAdi.ToLower().Contains(aranan))
                .Select(x => new {
                    x.SupplementID,
                    x.SupplementAdi,
                    x.SupplementFiyati,
                    x.SupplementStok,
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