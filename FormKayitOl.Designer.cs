namespace TarotFalDönemSonuProje
{
    partial class FormKayitOl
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
            txtYeniKullanici = new TextBox();
            txtYeniSifre = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnKaydet = new Button();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // txtYeniKullanici
            // 
            txtYeniKullanici.BackColor = Color.WhiteSmoke;
            txtYeniKullanici.Location = new Point(203, 61);
            txtYeniKullanici.Name = "txtYeniKullanici";
            txtYeniKullanici.Size = new Size(125, 23);
            txtYeniKullanici.TabIndex = 0;
            // 
            // txtYeniSifre
            // 
            txtYeniSifre.BackColor = Color.WhiteSmoke;
            txtYeniSifre.Location = new Point(203, 116);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.Size = new Size(125, 23);
            txtYeniSifre.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(47, 64);
            label1.Name = "label1";
            label1.Size = new Size(139, 17);
            label1.TabIndex = 2;
            label1.Text = "Kullanıcı adınızı girin:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(47, 122);
            label2.Name = "label2";
            label2.Size = new Size(123, 17);
            label2.TabIndex = 3;
            label2.Text = "Şifrenizi Belirleyin:";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.WhiteSmoke;
            btnKaydet.ForeColor = SystemColors.ControlText;
            btnKaydet.Location = new Point(216, 178);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 25);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.WhiteSmoke;
            btnGeri.ForeColor = SystemColors.ControlText;
            btnGeri.Location = new Point(216, 224);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FormKayitOl
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(btnKaydet);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtYeniSifre);
            Controls.Add(txtYeniKullanici);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            ForeColor = SystemColors.Info;
            Name = "FormKayitOl";
            Text = "FormKayitOl";
            Load += FormKayitOl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtYeniKullanici;
        private TextBox txtYeniSifre;
        private Label label1;
        private Label label2;
        private Button btnKaydet;
        private Button btnGeri;
    }
}