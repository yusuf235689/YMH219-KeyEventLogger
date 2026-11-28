namespace YMH219_KeyEventLogger
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDurum = new Label();
            lblIstatistik = new Label();
            Kayitlar = new ListBox();
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.Location = new Point(20, 18);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(142, 19);
            lblDurum.TabIndex = 0;
            lblDurum.Text = "Durum: Kayıt Kapalı";
            // 
            // lblIstatistik
            // 
            lblIstatistik.AutoSize = true;
            lblIstatistik.Font = new Font("Segoe UI", 9.5F);
            lblIstatistik.Location = new Point(300, 20);
            lblIstatistik.Name = "lblIstatistik";
            lblIstatistik.Size = new Size(146, 17);
            lblIstatistik.TabIndex = 1;
            lblIstatistik.Text = "Toplam Tuş: 0 | En Sık: -";
            // 
            // Kayitlar
            // 
            Kayitlar.BackColor = Color.Silver;
            Kayitlar.FormattingEnabled = true;
            Kayitlar.Location = new Point(196, 88);
            Kayitlar.Name = "Kayitlar";
            Kayitlar.Size = new Size(686, 364);
            Kayitlar.TabIndex = 2;
            // 
            // btnBaslat
            // 
            btnBaslat.BackColor = Color.Lime;
            btnBaslat.Location = new Point(20, 506);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(120, 35);
            btnBaslat.TabIndex = 3;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = false;
            // 
            // btnDurdur
            // 
            btnDurdur.BackColor = Color.FromArgb(192, 0, 0);
            btnDurdur.Location = new Point(156, 506);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(120, 35);
            btnDurdur.TabIndex = 4;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = false;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(300, 506);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(120, 35);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = SystemColors.ControlDarkDark;
            btnKaydet.Location = new Point(441, 506);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 35);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = ".txt Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            ClientSize = new Size(1113, 569);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            Controls.Add(Kayitlar);
            Controls.Add(lblIstatistik);
            Controls.Add(lblDurum);
            KeyPreview = true;
            Name = "Form1";
            Text = "YMH219 - Key Event Logger";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDurum;
        private Label lblIstatistik;
        private ListBox Kayitlar;
        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
    }
}