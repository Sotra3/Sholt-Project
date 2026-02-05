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
    public partial class kfc1 : Form
    {
        public double twister = 0;
        public double wings = 0;
        public double piletina = 0;
        public double box = 0;
        public double pomfrit = 0;
        public double chees=0;
        public double cena = 0;
        public kfc1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.StartPosition = FormStartPosition.CenterScreen;
            f2.Show();
            this.Hide();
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

        private void placanje_Click(object sender, EventArgs e)
        {
            if (chees + twister + pomfrit + box + wings + piletina == 0) MessageBox.Show("Morate izabrati barem jedan proizvod. ");
            else
            {
                placanje f3 = new placanje(this);
                cena = chees * 200 + twister * 390 + wings * 530 + piletina * 480 + box * 850 + pomfrit * 200;
                f3.StartPosition = FormStartPosition.CenterScreen;
                f3.ShowDialog();
            }
        }

        private void kfc1_Load(object sender, EventArgs e)
        {
        }
        private void minus1_Click(object sender, EventArgs e)
        {
            if (chees == 0)
            {
                chees = 0;
                label8.Text = Convert.ToString(chees);
            }
            else
                {
                chees--;
                label8.Text = Convert.ToString(chees);
                }
            }

        private void plus1_Click_1(object sender, EventArgs e)
        {
            chees++;
            label8.Text = Convert.ToString(chees);
        }

        private void minus2_Click(object sender, EventArgs e)
        {
            if (twister == 0)
            {
                twister = 0;
                label9.Text = Convert.ToString(twister);
            }
            else twister--;
            label9.Text = Convert.ToString(twister);
        }

        private void plus2_Click(object sender, EventArgs e)
        {
            twister++;
            label9.Text = Convert.ToString(twister);
        }

        private void minus3_Click(object sender, EventArgs e)
        {
            if (wings == 0) wings = 0;
            else wings--;
            label10.Text = Convert.ToString(wings);
        }

        private void plus3_Click(object sender, EventArgs e)
        {
            wings++;
            label10.Text = Convert.ToString(wings);
        }

        private void minus4_Click(object sender, EventArgs e)
        {
            if (piletina == 0) piletina = 0;
            else piletina--;
            label12.Text = Convert.ToString(piletina);
        }

        private void plus4_Click(object sender, EventArgs e)
        {
            piletina++;
            label12.Text = Convert.ToString(piletina);
        }

        private void minus5_Click(object sender, EventArgs e)
        {
            if (box == 0) box = 0;
            else box--;
            label13.Text = Convert.ToString(box);
        }

        private void plus5_Click(object sender, EventArgs e)
        {
            box++;
            label13.Text = Convert.ToString(box);
        }

        private void minus6_Click(object sender, EventArgs e)
        {
            if (pomfrit == 0) pomfrit = 0;
            else pomfrit--;
            label14.Text = Convert.ToString(pomfrit);
        }

        private void plus6_Click(object sender, EventArgs e)
        {
            pomfrit++;
            label14.Text = Convert.ToString(pomfrit);
        }
    }
}
