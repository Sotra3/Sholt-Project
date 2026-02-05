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
    public partial class poncho : Form
    {
        public double kapricoza = 0;
        public double margarita = 0;
        public double napolitana = 0;
        public double hawai = 0;
        public double sendvic = 0;
        public double palacinka = 0;
        public double cena = 0;
        public poncho()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox7_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox6_Click_1(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal) this.WindowState = FormWindowState.Maximized;
            else if (this.WindowState == FormWindowState.Maximized) this.WindowState = FormWindowState.Normal;
        }

        private void pictureBox5_Click_1(object sender, EventArgs e)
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
            f10.Show();
            this.Hide();
        }
        private void minus1_Click(object sender, EventArgs e)
        {
            if (kapricoza == 0)
            {
                kapricoza = 0;
                label8.Text = Convert.ToString(kapricoza);
            }
            else
            {
                kapricoza--;
                label8.Text = Convert.ToString(kapricoza);
            }
        }

        private void plus1_Click_1(object sender, EventArgs e)
        {
            kapricoza++;
            label8.Text = Convert.ToString(kapricoza);
        }

        private void minus2_Click(object sender, EventArgs e)
        {
            if (margarita == 0)
            {
                margarita = 0;
                label9.Text = Convert.ToString(margarita);
            }
            else margarita--;
            label9.Text = Convert.ToString(margarita);
        }

        private void plus2_Click(object sender, EventArgs e)
        {
            margarita++;
            label9.Text = Convert.ToString(margarita);
        }

        private void minus3_Click(object sender, EventArgs e)
        {
            if (napolitana == 0) napolitana = 0;
            else napolitana--;
            label10.Text = Convert.ToString(napolitana);
        }

        private void plus3_Click(object sender, EventArgs e)
        {
            napolitana++;
            label10.Text = Convert.ToString(napolitana);
        }

        private void minus4_Click(object sender, EventArgs e)
        {
            if (hawai == 0) hawai = 0;
            else hawai--;
            label12.Text = Convert.ToString(hawai);
        }

        private void plus4_Click(object sender, EventArgs e)
        {
            hawai++;
            label12.Text = Convert.ToString(hawai);
        }

        private void minus5_Click(object sender, EventArgs e)
        {
            if (sendvic == 0) sendvic = 0;
            else sendvic--;
            label13.Text = Convert.ToString(sendvic);
        }

        private void plus5_Click(object sender, EventArgs e)
        {
            sendvic++;
            label13.Text = Convert.ToString(sendvic);
        }

        private void minus6_Click(object sender, EventArgs e)
        {
            if (palacinka == 0) palacinka = 0;
            else palacinka--;
            label14.Text = Convert.ToString(palacinka);
        }

        private void plus6_Click(object sender, EventArgs e)
        {
            palacinka++;
            label14.Text = Convert.ToString(palacinka);
        }
        private void placanje_Click(object sender, EventArgs e)
        {
            if (kapricoza+margarita+napolitana+hawai+sendvic+palacinka == 0) MessageBox.Show("Morate izabrati barem jedan proizvod. ");
            else
            {
                placanje f3 = new placanje(this);
                cena = kapricoza * 830 + margarita * 780 + napolitana * 850 + hawai * 830 + sendvic * 300 + palacinka * 280;
                f3.StartPosition = FormStartPosition.CenterScreen;
                f3.ShowDialog();
            }
        }
        
    }
}
