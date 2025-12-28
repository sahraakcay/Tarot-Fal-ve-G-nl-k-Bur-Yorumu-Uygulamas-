namespace TarotFalDönemSonuProje
{
    partial class FormAdminGiris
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
            label1 = new Label();
            txtKullanici = new TextBox();
            label2 = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.InactiveCaptionText;
            label1.Location = new Point(79, 89);
            label1.Name = "label1";
            label1.Size = new Size(88, 17);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı:";
            // 
            // txtKullanici
            // 
            txtKullanici.BackColor = Color.WhiteSmoke;
            txtKullanici.Location = new Point(271, 82);
            txtKullanici.Name = "txtKullanici";
            txtKullanici.Size = new Size(125, 23);
            txtKullanici.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.InactiveCaptionText;
            label2.Location = new Point(79, 161);
            label2.Name = "label2";
            label2.Size = new Size(41, 17);
            label2.TabIndex = 2;
            label2.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.WhiteSmoke;
            txtSifre.Location = new Point(271, 154);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(125, 23);
            txtSifre.TabIndex = 3;
            // 
            // btnGiris
            // 
            btnGiris.BackColor = Color.WhiteSmoke;
            btnGiris.ForeColor = SystemColors.InactiveCaptionText;
            btnGiris.Location = new Point(285, 221);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(94, 34);
            btnGiris.TabIndex = 4;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.WhiteSmoke;
            btnGeri.ForeColor = SystemColors.InactiveCaptionText;
            btnGeri.Location = new Point(285, 284);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 29);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += btnGeri_Click;
            // 
            // FormAdminGiris
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGeri);
            Controls.Add(btnGiris);
            Controls.Add(txtSifre);
            Controls.Add(label2);
            Controls.Add(txtKullanici);
            Controls.Add(label1);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            ForeColor = SystemColors.Window;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAdminGiris";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormAdminGiris";
            Load += FormAdminGiris_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtKullanici;
        private Label label2;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnGeri;
    }
}