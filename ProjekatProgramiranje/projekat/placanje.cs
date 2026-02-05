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
    public partial class placanje : Form
    {
        private poncho poncho;
        private walter walter;
        private mcdonalds mcdonalds;
        private kfc1 kfc;
        private double trenutnaCena;
        private double popust = 1.0;
        public placanje()
        {
            InitializeComponent();
        }

        public placanje(poncho form)
        {
            InitializeComponent();
            this.poncho = form;
        }
        public placanje(walter form)
        {
            InitializeComponent();
            this.walter = form;
        }
        public placanje(mcdonalds form)
        {
            InitializeComponent();
            this.mcdonalds = form;
        }
        public placanje(kfc1 form)
        {
            InitializeComponent();
            this.kfc = form;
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
            this.Close();
        }

        private void placanje_Load(object sender, EventArgs e)
        {
            if (kfc != null)
            {
                if (kfc.chees > 0) Korpa.Items.Add(kfc.chees + "x Cheesburger");
                if (kfc.twister > 0) Korpa.Items.Add(kfc.twister + "x Twister");
                if (kfc.wings > 0) Korpa.Items.Add(kfc.wings + "x Hot wings");
                if (kfc.piletina > 0) Korpa.Items.Add(kfc.piletina + "x Komadi piletine");
                if (kfc.box > 0) Korpa.Items.Add(kfc.box + "x Classic box");
                if (kfc.pomfrit > 0) Korpa.Items.Add(kfc.pomfrit + "x Pomfrit");
            }
            else if (mcdonalds != null)
            {   if (mcdonalds.BigMac > 0) Korpa.Items.Add(mcdonalds.BigMac + "x BigMac");
                if (mcdonalds.Cheese > 0) Korpa.Items.Add(mcdonalds.Cheese + "x Cheeseburger");
                if (mcdonalds.Nugets > 0) Korpa.Items.Add(mcdonalds.Nugets + "x Nugets");
                if (mcdonalds.Pomfrit > 0) Korpa.Items.Add(mcdonalds.Pomfrit + "x Pomfrit");
                if (mcdonalds.Pita > 0) Korpa.Items.Add(mcdonalds.Pita + "x Pita");
                if (mcdonalds.McFlurry > 0) Korpa.Items.Add(mcdonalds.McFlurry + "x McFlurry");
            }
            else if (walter != null)
            {
                if (walter.cevapi > 0) Korpa.Items.Add(walter.cevapi+ "x Ćevapi");
                if (walter.pljeskavica > 0) Korpa.Items.Add(walter.pljeskavica + "x Pljeskavica");
                if (walter.file > 0) Korpa.Items.Add(walter.file + "x Pileći file");
                if (walter.biftek > 0) Korpa.Items.Add(walter.biftek + "x Biftek");
                if (walter.dzigerica > 0) Korpa.Items.Add(walter.dzigerica + "x Dzigerica");
                if (walter.tulumba > 0) Korpa.Items.Add(walter.tulumba + "x Tulumba");
            }
            else if(poncho!=null)
            {
                if (poncho.kapricoza > 0) Korpa.Items.Add(poncho.kapricoza + "x Capriccioza");
                if (poncho.margarita > 0) Korpa.Items.Add(poncho.margarita + "x Margarita");
                if (poncho.napolitana > 0) Korpa.Items.Add(poncho.napolitana + "x Napolitana");
                if (poncho.hawai > 0) Korpa.Items.Add(poncho.hawai + "x Hawai");
                if (poncho.sendvic > 0) Korpa.Items.Add(poncho.sendvic + "x Sendvič");
                if (poncho.palacinka > 0) Korpa.Items.Add(poncho.palacinka + "x Palačinka");
            }
            cena.Text = "0";
            cena.Visible = false;
            Naruci.Enabled = false;
            kupon.Visible = false;
            kupon1.Visible = false;

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (kfc != null) trenutnaCena = kfc.cena;
            else if (mcdonalds != null) trenutnaCena = mcdonalds.cena;
            else if (walter != null) trenutnaCena = walter.cena;
            else if (poncho != null) trenutnaCena = poncho.cena;
            double i=0;
            string a=Opstina.Text;
            if (Convert.ToString(a) == "Stari grad") i=70;
            if (Convert.ToString(a) == "Vračar") i = 90;
            if (Convert.ToString(a) == "Savski Venac") i = 90;
            if (Convert.ToString(a) == "Zvezdara") i = 110;
            if (Convert.ToString(a) == "Novi Beograd") i = 110;
            if (Convert.ToString(a) == "Voždovac") i = 140;
            if (Convert.ToString(a) == "Rakovica") i = 140;
            if (Convert.ToString(a) == "Zemun") i = 150;
            if (Convert.ToString(a) == "Čukarica") i = 150;
            if (Convert.ToString(a) == "Palilula") i = 170;
            trenutnaCena += i;
            trenutnaCena *= popust;
            cena.Text = "Ukupna cena je " + Convert.ToString(trenutnaCena) + " dinara.";
            cena.Visible = true;
            Naruci.Enabled = true; 
            kupon.Visible = true;
            kupon.Enabled = true;
            kupon1.Visible = true;
            kupon1.Enabled = true;
        }

        private void Opstina_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void kupon_KeyDown(object sender, KeyEventArgs e)
        {
            if (Keys.Enter == e.KeyCode)
            {
                if (kupon.Text == "popust" || kupon.Text == "Popust")
                {
                    popust = 0.8;
                    cena.Text = "Ukupna cena je " + Convert.ToString(trenutnaCena * popust) + " dinara.";
                    kupon1.Dispose();
                    kupon.Dispose();
                    MessageBox.Show("Dobili ste 20% popusta!");
                }
                else MessageBox.Show("Uneli ste nevažeći kupon.");
            }
        }

            private void kupon_TextChanged(object sender, EventArgs e)
        {

        }

        private void Naruci_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Uspešno ste naručili dostavu!");
            this.Close();
            if (kfc!=null && kfc.Visible) kfc.Close();
            if (mcdonalds!=null && mcdonalds.Visible) mcdonalds.Close();
            if (poncho!=null && poncho.Visible) poncho.Close();
            if (walter != null && walter.Visible) walter.Close();
            Form1 f1 = new Form1();
            f1.Show();
        }
    }
}
