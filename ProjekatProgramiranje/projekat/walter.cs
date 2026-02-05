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
    public partial class walter : Form
    {
        public double cevapi = 0;
        public double pljeskavica = 0;
        public double file = 0;
        public double biftek = 0;
        public double dzigerica = 0;
        public double tulumba = 0;
        public double cena = 0;
        public walter()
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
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

        private void button1_Click(object sender, EventArgs e)
        {
            placanje f10 = new placanje(this);
            f10.StartPosition = FormStartPosition.CenterScreen;
            f10.Show();
            this.Hide();
        }

        private void placanje_Click(object sender, EventArgs e)
        {
            if (cevapi+pljeskavica+file+biftek+dzigerica+tulumba == 0) MessageBox.Show("Morate izabrati barem jedan proizvod. ");
            else
            {
                placanje f3 = new placanje(this);
                cena = cevapi * 550 + pljeskavica * 340 + file * 360 + biftek * 1220 + dzigerica * 390 + tulumba * 220;
                f3.StartPosition = FormStartPosition.CenterScreen;
                f3.ShowDialog();
            }
        }

        private void Cheeseburger_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void minus1_Click(object sender, EventArgs e)
        {
            if (cevapi == 0)
            {
                cevapi = 0;
                label8.Text = Convert.ToString(cevapi);
            }
            else
            {
                cevapi--;
                label8.Text = Convert.ToString(cevapi);
            }
        }
        private void plus1_Click_1(object sender, EventArgs e)
        {
            cevapi++;
            label8.Text = Convert.ToString(cevapi);
        }

        private void minus2_Click(object sender, EventArgs e)
        {
            if (pljeskavica == 0)
            {
                pljeskavica = 0;
                label9.Text = Convert.ToString(pljeskavica);
            }
            else pljeskavica--;
            label9.Text = Convert.ToString(pljeskavica);
        }

        private void plus2_Click(object sender, EventArgs e)
        {
            pljeskavica++;
            label9.Text = Convert.ToString(pljeskavica);
        }

        private void minus3_Click(object sender, EventArgs e)
        {
            if (file == 0) file = 0;
            else file--;
            label10.Text = Convert.ToString(file);
        }

        private void plus3_Click(object sender, EventArgs e)
        {
            file++;
            label10.Text = Convert.ToString(file);
        }

        private void minus4_Click(object sender, EventArgs e)
        {
            if (biftek == 0) biftek = 0;
            else biftek--;
            label12.Text = Convert.ToString(biftek);
        }

        private void plus4_Click(object sender, EventArgs e)
        {
            biftek++;
            label12.Text = Convert.ToString(biftek);
        }

        private void minus5_Click(object sender, EventArgs e)
        {
            if (dzigerica == 0) dzigerica = 0;
            else dzigerica--;
            label13.Text = Convert.ToString(dzigerica);
        }

        private void plus5_Click(object sender, EventArgs e)
        {
            dzigerica++;
            label13.Text = Convert.ToString(dzigerica);
        }

        private void minus6_Click(object sender, EventArgs e)
        {
            if (tulumba == 0) tulumba = 0;
            else tulumba--;
            label14.Text = Convert.ToString(tulumba);
        }

        private void plus6_Click(object sender, EventArgs e)
        {
            tulumba++;
            label14.Text = Convert.ToString(tulumba);
        }
    }
}
