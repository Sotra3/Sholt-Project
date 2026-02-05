using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projekat
{
    public partial class mcdonalds : Form
    {
        public double BigMac = 0;
        public double Cheese = 0;
        public double Nugets = 0;
        public double Pomfrit = 0;
        public double Pita = 0;
        public double McFlurry = 0;
        public double cena = 0;
        public mcdonalds()
        {
            InitializeComponent();
        }



        private void pictureBox7_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal) this.WindowState = FormWindowState.Maximized;
            else if (this.WindowState == FormWindowState.Maximized) this.WindowState = FormWindowState.Normal;
        }

            private void pictureBox5_Click(object sender, EventArgs e)
        {
            poruka f3 = new poruka();
            f3.StartPosition = FormStartPosition.CenterScreen;
            f3.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.StartPosition = FormStartPosition.CenterScreen;
            f2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            placanje f10 = new placanje();
            f10.StartPosition = FormStartPosition.CenterScreen;
            f10.ShowDialog();
            this.Hide();
        }

        private void mcdonalds_Load(object sender, EventArgs e)
        {

        }

        private void minus1_Click(object sender, EventArgs e)
        {
            if (BigMac == 0)
            {
                BigMac = 0;
                label8.Text = Convert.ToString(BigMac);
            }
            else
            {
                BigMac--;
                label8.Text = Convert.ToString(BigMac);
            }
        }

        private void plus1_Click(object sender, EventArgs e)
        {
            BigMac++;
            label8.Text = Convert.ToString(BigMac);
        }

        private void minus2_Click(object sender, EventArgs e)
        {
            if (Cheese == 0)
            {
                Cheese = 0;
                label9.Text = Convert.ToString(Cheese);
            }
            else
            {
                Cheese--;
                label9.Text = Convert.ToString(Cheese);
            }
        }

        private void minus3_Click(object sender, EventArgs e)
        {
            if (Nugets == 0)
            {
                Nugets = 0;
                label10.Text = Convert.ToString(Nugets);
            }
            else
            {
                Nugets--;
                label10.Text = Convert.ToString(Nugets);
            }
        }

        private void minus4_Click(object sender, EventArgs e)
        {
            if (Pomfrit == 0)
            {
                Pomfrit = 0;
                label12.Text = Convert.ToString(Pomfrit);
            }
            else
            {
                Pomfrit--;
                label12.Text = Convert.ToString(Pomfrit);
            }
        }

        private void minus5_Click(object sender, EventArgs e)
        {
            if (Pita == 0)
            {
                Pita = 0;
                label13.Text = Convert.ToString(Pita);
            }
            else
            {
                Pita--;
                label13.Text = Convert.ToString(Pita);
            }
        }

        private void minus6_Click(object sender, EventArgs e)
        {
            if (McFlurry == 0)
            {
                McFlurry = 0;
                label14.Text = Convert.ToString(McFlurry);
            }
            else
            {
                McFlurry--;
                label14.Text = Convert.ToString(McFlurry);
            }
        }

        private void plus2_Click(object sender, EventArgs e)
        {
            Cheese++;
            label9.Text = Convert.ToString(Cheese);
        }

        private void plus3_Click(object sender, EventArgs e)
        {
            Nugets++;
            label10.Text = Convert.ToString(Nugets);
        }

        private void plus4_Click(object sender, EventArgs e)
        {
            Pomfrit++;
            label12.Text = Convert.ToString(Pomfrit);
        }

        private void plus5_Click(object sender, EventArgs e)
        {
            Pita++;
            label13.Text = Convert.ToString(Pita);
        }

        private void plus6_Click(object sender, EventArgs e)
        {
            McFlurry++;
            label14.Text = Convert.ToString(McFlurry);
        }

        private void placanje_Click(object sender, EventArgs e)
        {
            if (BigMac+Cheese+Nugets+Pomfrit+Pita+McFlurry == 0) MessageBox.Show("Morate izabrati barem jedan proizvod. ");
            else
            {
                placanje f3 = new placanje(this);
                cena = BigMac * 340 + Cheese * 160 + Nugets * 340 + Pomfrit * 150 + Pita * 260 + McFlurry * 220;
                f3.StartPosition = FormStartPosition.CenterScreen;
                f3.ShowDialog();
            }
        }
    }
}
