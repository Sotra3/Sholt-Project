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
    public partial class Form2 : Form
    {

        public Form2()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            kfc1 f5 = new kfc1();
            f5.StartPosition = FormStartPosition.CenterScreen;
            f5.Show();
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

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            mcdonalds f4 = new mcdonalds();
            f4.StartPosition = FormStartPosition.CenterScreen;
            f4.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            walter f6 = new walter();
            f6.StartPosition = FormStartPosition.CenterScreen;
            f6.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            poncho f7 = new poncho();
            f7.StartPosition = FormStartPosition.CenterScreen;
            f7.Show();
            this.Hide();
        }

        private void pictureBox2_Click_2(object sender, EventArgs e)
        {
            Form1 f2 = new Form1();
            f2.StartPosition = FormStartPosition.CenterScreen;
            f2.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
