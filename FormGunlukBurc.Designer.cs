namespace TarotFalDönemSonuProje
{
    partial class FormGunlukBurc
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
            lblBaslik = new Label();
            cmbBurc = new ComboBox();
            btnYorum = new Button();
            lblYorum = new Label();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(73, 42);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(115, 17);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Burcunuzu Seçin";
            lblBaslik.Click += label1_Click;
            // 
            // cmbBurc
            // 
            cmbBurc.BackColor = Color.WhiteSmoke;
            cmbBurc.FormattingEnabled = true;
            cmbBurc.Items.AddRange(new object[] { "Koç", "Boğa", "İkizler", "Yengeç", "Aslan", "Başak", "Terazi", "Akrep", "Yay", "Oğlak", "Kova", "Balık" });
            cmbBurc.Location = new Point(73, 85);
            cmbBurc.Name = "cmbBurc";
            cmbBurc.Size = new Size(151, 25);
            cmbBurc.TabIndex = 1;
            // 
            // btnYorum
            // 
            btnYorum.BackColor = Color.WhiteSmoke;
            btnYorum.Location = new Point(409, 34);
            btnYorum.Name = "btnYorum";
            btnYorum.Size = new Size(151, 25);
            btnYorum.TabIndex = 2;
            btnYorum.Text = "Yorumu Göster";
            btnYorum.UseVisualStyleBackColor = false;
            btnYorum.Click += btnYorum_Click;
            // 
            // lblYorum
            // 
            lblYorum.AutoSize = true;
            lblYorum.Location = new Point(409, 85);
            lblYorum.Name = "lblYorum";
            lblYorum.Size = new Size(0, 17);
            lblYorum.TabIndex = 3;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.WhiteSmoke;
            btnGeri.Location = new Point(73, 175);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 4;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FormGunlukBurc
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(lblYorum);
            Controls.Add(btnYorum);
            Controls.Add(cmbBurc);
            Controls.Add(lblBaslik);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormGunlukBurc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormGunlukBurc";
            Load += FormGunlukBurc_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private ComboBox cmbBurc;
        private Button btnYorum;
        private Label lblYorum;
        private Button btnGeri;
    }
}