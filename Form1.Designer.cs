namespace TarotFalDönemSonuProje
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
            lblBaslik = new Label();
            btnMisafir = new Button();
            btnUye = new Button();
            btnAdmin = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(287, 33);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(91, 17);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Hoş Geldiniz!";
            lblBaslik.Click += label1_Click;
            // 
            // btnMisafir
            // 
            btnMisafir.BackColor = Color.WhiteSmoke;
            btnMisafir.Location = new Point(264, 78);
            btnMisafir.Name = "btnMisafir";
            btnMisafir.Size = new Size(150, 25);
            btnMisafir.TabIndex = 8;
            btnMisafir.Text = "Misafir Girişi";
            btnMisafir.UseVisualStyleBackColor = false;
            btnMisafir.Click += btnGiris_Click;
            // 
            // btnUye
            // 
            btnUye.BackColor = Color.WhiteSmoke;
            btnUye.Location = new Point(267, 135);
            btnUye.Name = "btnUye";
            btnUye.Size = new Size(147, 25);
            btnUye.TabIndex = 9;
            btnUye.Text = "Üye Girişi";
            btnUye.UseVisualStyleBackColor = false;
            btnUye.Click += btnUye_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.WhiteSmoke;
            btnAdmin.Location = new Point(267, 196);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(147, 25);
            btnAdmin.TabIndex = 10;
            btnAdmin.Text = "Admin Girişi";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.WhiteSmoke;
            button1.Location = new Point(287, 259);
            button1.Name = "button1";
            button1.Size = new Size(94, 25);
            button1.TabIndex = 11;
            button1.Text = "Kayıt Ol";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(button1);
            Controls.Add(btnAdmin);
            Controls.Add(btnUye);
            Controls.Add(btnMisafir);
            Controls.Add(lblBaslik);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tarot Falı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private RadioButton rbMisafir;
        private RadioButton rbUye;
        private RadioButton rbAdmin;
        private Label lblKullanici;
        private TextBox txtKullanici;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnMisafir;
        private Button btnUye;
        private Button btnAdmin;
        private Button button1;
    }
}
