namespace TarotFalDönemSonuProje
{
    partial class FormUyeGirisYap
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
            txtKullanici = new TextBox();
            txtSifre = new TextBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // txtKullanici
            // 
            txtKullanici.BackColor = Color.WhiteSmoke;
            txtKullanici.Location = new Point(333, 58);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(125, 23);
            txtKullanici.TabIndex = 0;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.WhiteSmoke;
            txtSifre.Location = new Point(333, 134);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(125, 23);
            txtSifre.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(155, 64);
            label1.Name = "label1";
            label1.Size = new Size(143, 17);
            label1.TabIndex = 2;
            label1.Text = "Kullanıcı Adını Giriniz:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(155, 137);
            label2.Name = "label2";
            label2.Size = new Size(106, 17);
            label2.TabIndex = 3;
            label2.Text = "Şifrenizi Giriniz:";
            // 
            // button1
            // 
            button1.BackColor = Color.WhiteSmoke;
            button1.Location = new Point(345, 190);
            button1.Name = "button1";
            button1.Size = new Size(94, 25);
            button1.TabIndex = 4;
            button1.Text = "Giriş Yap";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.WhiteSmoke;
            btnGeri.Location = new Point(345, 242);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FormUyeGirisYap
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtSifre);
            Controls.Add(txtKullanici);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormUyeGirisYap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormUyeGirisYap";
            Load += FormUyeGirisYap_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKullanici;
        private TextBox txtSifre;
        private Label label1;
        private Label label2;
        private Button button1;
        private Button btnGeri;
    }
}