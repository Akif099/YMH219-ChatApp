namespace ChatIstemci
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSunucu = new Label();
            txtSunucu = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblAd = new Label();
            txtKullaniciAdi = new TextBox();
            btnBaglan = new Button();
            btnKes = new Button();
            lblDurum = new Label();
            lstMesajlar = new ListBox();
            lblKullanicilar = new Label();
            lstKullanicilar = new ListBox();
            lblIpucu = new Label();
            lblAlici = new Label();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnGecmisKaydet = new Button();
            SuspendLayout();
            //
            // lblSunucu
            //
            lblSunucu.AutoSize = true;
            lblSunucu.Location = new Point(12, 16);
            lblSunucu.Name = "lblSunucu";
            lblSunucu.Size = new Size(48, 15);
            lblSunucu.TabIndex = 0;
            lblSunucu.Text = "Sunucu:";
            //
            // txtSunucu
            //
            txtSunucu.Location = new Point(64, 12);
            txtSunucu.Name = "txtSunucu";
            txtSunucu.Size = new Size(110, 23);
            txtSunucu.TabIndex = 1;
            txtSunucu.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(184, 16);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(220, 12);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(60, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "5000";
            //
            // lblAd
            //
            lblAd.AutoSize = true;
            lblAd.Location = new Point(292, 16);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(81, 15);
            lblAd.TabIndex = 4;
            lblAd.Text = "Kullanıcı adı:";
            //
            // txtKullaniciAdi
            //
            txtKullaniciAdi.Location = new Point(377, 12);
            txtKullaniciAdi.MaxLength = 20;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(120, 23);
            txtKullaniciAdi.TabIndex = 5;
            //
            // btnBaglan
            //
            btnBaglan.Location = new Point(508, 9);
            btnBaglan.Name = "btnBaglan";
            btnBaglan.Size = new Size(110, 29);
            btnBaglan.TabIndex = 6;
            btnBaglan.Text = "Bağlan";
            btnBaglan.UseVisualStyleBackColor = true;
            //
            // btnKes
            //
            btnKes.Location = new Point(626, 9);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(122, 29);
            btnKes.TabIndex = 7;
            btnKes.Text = "Bağlantıyı Kes";
            btnKes.UseVisualStyleBackColor = true;
            //
            // lblDurum
            //
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Location = new Point(12, 46);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(560, 20);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "● Bağlı değil";
            //
            // lstMesajlar
            //
            lstMesajlar.FormattingEnabled = true;
            lstMesajlar.HorizontalScrollbar = true;
            lstMesajlar.Location = new Point(12, 70);
            lstMesajlar.Name = "lstMesajlar";
            lstMesajlar.Size = new Size(560, 334);
            lstMesajlar.TabIndex = 9;
            //
            // lblKullanicilar
            //
            lblKullanicilar.AutoSize = true;
            lblKullanicilar.Location = new Point(585, 50);
            lblKullanicilar.Name = "lblKullanicilar";
            lblKullanicilar.Size = new Size(80, 15);
            lblKullanicilar.TabIndex = 10;
            lblKullanicilar.Text = "Çevrimiçi (0)";
            //
            // lstKullanicilar
            //
            lstKullanicilar.FormattingEnabled = true;
            lstKullanicilar.Location = new Point(585, 70);
            lstKullanicilar.Name = "lstKullanicilar";
            lstKullanicilar.Size = new Size(163, 289);
            lstKullanicilar.TabIndex = 11;
            //
            // lblIpucu
            //
            lblIpucu.ForeColor = Color.DimGray;
            lblIpucu.Location = new Point(585, 364);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Size = new Size(163, 40);
            lblIpucu.TabIndex = 12;
            lblIpucu.Text = "Özel mesaj için listeden bir kişi seçin.";
            //
            // lblAlici
            //
            lblAlici.AutoSize = true;
            lblAlici.Location = new Point(12, 418);
            lblAlici.Name = "lblAlici";
            lblAlici.Size = new Size(77, 15);
            lblAlici.TabIndex = 13;
            lblAlici.Text = "Alıcı: Herkes";
            //
            // txtMesaj
            //
            txtMesaj.Location = new Point(12, 440);
            txtMesaj.MaxLength = 500;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(440, 23);
            txtMesaj.TabIndex = 14;
            //
            // btnGonder
            //
            btnGonder.Location = new Point(460, 437);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(112, 29);
            btnGonder.TabIndex = 15;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            //
            // btnGecmisKaydet
            //
            btnGecmisKaydet.Location = new Point(585, 437);
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(163, 29);
            btnGecmisKaydet.TabIndex = 16;
            btnGecmisKaydet.Text = "Geçmişi Kaydet (.txt)";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 480);
            Controls.Add(btnGecmisKaydet);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(lblAlici);
            Controls.Add(lblIpucu);
            Controls.Add(lstKullanicilar);
            Controls.Add(lblKullanicilar);
            Controls.Add(lstMesajlar);
            Controls.Add(lblDurum);
            Controls.Add(btnKes);
            Controls.Add(btnBaglan);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblAd);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtSunucu);
            Controls.Add(lblSunucu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat İstemcisi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSunucu;
        private TextBox txtSunucu;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblAd;
        private TextBox txtKullaniciAdi;
        private Button btnBaglan;
        private Button btnKes;
        private Label lblDurum;
        private ListBox lstMesajlar;
        private Label lblKullanicilar;
        private ListBox lstKullanicilar;
        private Label lblIpucu;
        private Label lblAlici;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnGecmisKaydet;
    }
}
