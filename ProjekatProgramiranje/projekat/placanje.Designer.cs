namespace projekat
{
    partial class placanje
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(placanje));
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.Korpa = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Naruci = new System.Windows.Forms.Button();
            this.Opstina = new System.Windows.Forms.ComboBox();
            this.cena = new System.Windows.Forms.Label();
            this.kupon = new System.Windows.Forms.TextBox();
            this.kupon1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox5
            // 
            this.pictureBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(762, 1);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(35, 35);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 13;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // pictureBox6
            // 
            this.pictureBox6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(723, 1);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(35, 35);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 12;
            this.pictureBox6.TabStop = false;
            this.pictureBox6.Click += new System.EventHandler(this.pictureBox6_Click);
            // 
            // pictureBox7
            // 
            this.pictureBox7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox7.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(682, 1);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(35, 35);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox7.TabIndex = 11;
            this.pictureBox7.TabStop = false;
            this.pictureBox7.Click += new System.EventHandler(this.pictureBox7_Click);
            // 
            // Korpa
            // 
            this.Korpa.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Korpa.FormattingEnabled = true;
            this.Korpa.ItemHeight = 20;
            this.Korpa.Location = new System.Drawing.Point(24, 122);
            this.Korpa.Name = "Korpa";
            this.Korpa.Size = new System.Drawing.Size(190, 284);
            this.Korpa.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(67, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 45);
            this.label1.TabIndex = 15;
            this.label1.Text = "Korpa:";
            // 
            // Naruci
            // 
            this.Naruci.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Naruci.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Naruci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Naruci.Enabled = false;
            this.Naruci.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Naruci.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Naruci.Location = new System.Drawing.Point(568, 330);
            this.Naruci.Name = "Naruci";
            this.Naruci.Size = new System.Drawing.Size(206, 76);
            this.Naruci.TabIndex = 16;
            this.Naruci.Text = "Naruči:";
            this.Naruci.UseVisualStyleBackColor = true;
            this.Naruci.Click += new System.EventHandler(this.Naruci_Click);
            // 
            // Opstina
            // 
            this.Opstina.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Opstina.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Opstina.FormattingEnabled = true;
            this.Opstina.Items.AddRange(new object[] {
            "Čukarica",
            "Novi Beograd",
            "Palilula",
            "Rakovica",
            "Savski Venac",
            "Stari grad",
            "Voždovac",
            "Vračar",
            "Zemun",
            "Zvezdara"});
            this.Opstina.Location = new System.Drawing.Point(266, 122);
            this.Opstina.Name = "Opstina";
            this.Opstina.Size = new System.Drawing.Size(185, 28);
            this.Opstina.Sorted = true;
            this.Opstina.TabIndex = 17;
            this.Opstina.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.Opstina.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Opstina_KeyPress);
            // 
            // cena
            // 
            this.cena.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cena.AutoSize = true;
            this.cena.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cena.Location = new System.Drawing.Point(229, 378);
            this.cena.Name = "cena";
            this.cena.Size = new System.Drawing.Size(65, 28);
            this.cena.TabIndex = 18;
            this.cena.Text = "label2";
            // 
            // kupon
            // 
            this.kupon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.kupon.Location = new System.Drawing.Point(598, 122);
            this.kupon.Name = "kupon";
            this.kupon.Size = new System.Drawing.Size(160, 34);
            this.kupon.TabIndex = 19;
            this.kupon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.kupon.Visible = false;
            this.kupon.TextChanged += new System.EventHandler(this.kupon_TextChanged);
            this.kupon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.kupon_KeyDown);
            // 
            // kupon1
            // 
            this.kupon1.AutoSize = true;
            this.kupon1.Location = new System.Drawing.Point(627, 99);
            this.kupon1.Name = "kupon1";
            this.kupon1.Size = new System.Drawing.Size(106, 20);
            this.kupon1.TabIndex = 20;
            this.kupon1.Text = "Unesite kupon:";
            this.kupon1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(266, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Izaberite mesto dostave";
            // 
            // placanje
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.kupon1);
            this.Controls.Add(this.kupon);
            this.Controls.Add(this.cena);
            this.Controls.Add(this.Opstina);
            this.Controls.Add(this.Naruci);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Korpa);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pictureBox7);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "placanje";
            this.Text = "placanje";
            this.Load += new System.EventHandler(this.placanje_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private ListBox Korpa;
        private Label label1;
        private Button Naruci;
        private Label cena;
        private Label UkupnaCena;
        private Label label3;
        private Label Cena;
        private ComboBox Opstina;
        private TextBox kupon;
        private Label kupon1;
        private Label label2;
    }
}