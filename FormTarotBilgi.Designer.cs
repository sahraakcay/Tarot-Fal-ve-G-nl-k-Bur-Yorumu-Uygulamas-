namespace TarotFalDönemSonuProje
{
    partial class FormTarotBilgi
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
            lblAd = new Label();
            txtAd = new TextBox();
            label1 = new Label();
            cmbBurc = new ComboBox();
            btnFalGor = new Button();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(92, 76);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(50, 17);
            lblAd.TabIndex = 0;
            lblAd.Text = "Adınız:";
            // 
            // txtAd
            // 
            txtAd.BackColor = Color.WhiteSmoke;
            txtAd.Location = new Point(187, 71);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(159, 23);
            txtAd.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 130);
            label1.Name = "label1";
            label1.Size = new Size(72, 17);
            label1.TabIndex = 2;
            label1.Text = "Burcunuz:";
            // 
            // cmbBurc
            // 
            cmbBurc.ForeColor = Color.WhiteSmoke;
            cmbBurc.FormattingEnabled = true;
            cmbBurc.Items.AddRange(new object[] { "Koç", "Boğa", "İkizler", "Yengeç", "Aslan", "Başak", "Terazi", "Akrep", "Yay", "Oğlak", "Kova", "Balık", "" });
            cmbBurc.Location = new Point(187, 123);
            cmbBurc.Name = "cmbBurc";
            cmbBurc.Size = new Size(159, 25);
            cmbBurc.TabIndex = 3;
            // 
            // btnFalGor
            // 
            btnFalGor.ForeColor = Color.WhiteSmoke;
            btnFalGor.Location = new Point(213, 178);
            btnFalGor.Name = "btnFalGor";
            btnFalGor.Size = new Size(94, 25);
            btnFalGor.TabIndex = 4;
            btnFalGor.Text = "Falımı Gör";
            btnFalGor.UseVisualStyleBackColor = true;
            btnFalGor.Click += btnFalGor_Click;
            // 
            // btnGeri
            // 
            btnGeri.ForeColor = Color.WhiteSmoke;
            btnGeri.Location = new Point(213, 229);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += button1_Click;
            // 
            // FormTarotBilgi
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(btnFalGor);
            Controls.Add(cmbBurc);
            Controls.Add(label1);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            Name = "FormTarotBilgi";
            Text = "FormTarotBilgi";
            Load += FormTarotBilgi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private TextBox txtAd;
        private Label label1;
        private ComboBox cmbBurc;
        private Button btnFalGor;
        private Button btnGeri;
    }
}