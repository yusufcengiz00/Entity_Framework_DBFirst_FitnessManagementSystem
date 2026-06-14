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
    public partial class AnaEkran : Form
    {
        public AnaEkran()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Antrenor antrenor = new Antrenor();
            antrenor.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            UyeEkran uyeEkran = new UyeEkran();
            uyeEkran.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            SalonEkran salon = new SalonEkran();
            salon.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SupplementlerEkran supplementlerEkran = new SupplementlerEkran();
            supplementlerEkran.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RaporEkran rapor = new RaporEkran();
            rapor.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
