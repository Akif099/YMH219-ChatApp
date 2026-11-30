namespace ChatSunucu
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
            lblPort = new Label();
            txtPort = new TextBox();
            btnBaslat = new Button();
            btnDurdur = new Button();
            lblDurum = new Label();
            lblIstemciler = new Label();
            lstIstemciler = new ListBox();
            lblLog = new Label();
            lstLog = new ListBox();
            btnLogKaydet = new Button();
            SuspendLayout();
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 16);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 0;
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(55, 12);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(80, 23);
            txtPort.TabIndex = 1;
            txtPort.Text = "5000";
            //
            // btnBaslat
            //
            btnBaslat.Location = new Point(150, 9);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(120, 29);
            btnBaslat.TabIndex = 2;
            btnBaslat.Text = "Sunucuyu Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            //
            // btnDurdur
            //
            btnDurdur.Location = new Point(280, 9);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(120, 29);
            btnDurdur.TabIndex = 3;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            //
            // lblDurum
            //
            lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Location = new Point(415, 15);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(333, 20);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "● Sunucu kapalı";
            //
            // lblIstemciler
            //
            lblIstemciler.AutoSize = true;
            lblIstemciler.Location = new Point(12, 52);
            lblIstemciler.Name = "lblIstemciler";
            lblIstemciler.Size = new Size(140, 15);
            lblIstemciler.TabIndex = 5;
            lblIstemciler.Text = "Bağlı istemciler (0)";
            //
            // lstIstemciler
            //
            lstIstemciler.FormattingEnabled = true;
            lstIstemciler.HorizontalScrollbar = true;
            lstIstemciler.Location = new Point(12, 72);
            lstIstemciler.Name = "lstIstemciler";
            lstIstemciler.Size = new Size(300, 364);
            lstIstemciler.TabIndex = 6;
            //
            // lblLog
            //
            lblLog.AutoSize = true;
            lblLog.Location = new Point(330, 52);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(80, 15);
            lblLog.TabIndex = 7;
            lblLog.Text = "Olay günlüğü";
            //
            // lstLog
            //
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new Point(330, 72);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(418, 364);
            lstLog.TabIndex = 8;
            //
            // btnLogKaydet
            //
            btnLogKaydet.Location = new Point(588, 444);
            btnLogKaydet.Name = "btnLogKaydet";
            btnLogKaydet.Size = new Size(160, 29);
            btnLogKaydet.TabIndex = 9;
            btnLogKaydet.Text = "Günlüğü Kaydet (.txt)";
            btnLogKaydet.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 485);
            Controls.Add(btnLogKaydet);
            Controls.Add(lstLog);
            Controls.Add(lblLog);
            Controls.Add(lstIstemciler);
            Controls.Add(lblIstemciler);
            Controls.Add(lblDurum);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat Sunucusu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private TextBox txtPort;
        private Button btnBaslat;
        private Button btnDurdur;
        private Label lblDurum;
        private Label lblIstemciler;
        private ListBox lstIstemciler;
        private Label lblLog;
        private ListBox lstLog;
        private Button btnLogKaydet;
    }
}
