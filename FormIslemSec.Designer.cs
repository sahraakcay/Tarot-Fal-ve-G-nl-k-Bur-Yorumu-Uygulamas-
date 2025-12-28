namespace TarotFalDönemSonuProje
{
    partial class FormIslemSec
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
            btnGunlukBurc = new Button();
            btnTarot = new Button();
            btnAdmin = new Button();
            btnCikis = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblBaslik.Location = new Point(242, 61);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(201, 17);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Yapmak istediğiniz işlemi seçin";
            // 
            // btnGunlukBurc
            // 
            btnGunlukBurc.BackColor = Color.WhiteSmoke;
            btnGunlukBurc.Location = new Point(263, 107);
            btnGunlukBurc.Name = "btnGunlukBurc";
            btnGunlukBurc.Size = new Size(175, 25);
            btnGunlukBurc.TabIndex = 1;
            btnGunlukBurc.Text = "Günlük Burç Yorumu";
            btnGunlukBurc.UseVisualStyleBackColor = false;
            btnGunlukBurc.Click += btnGunlukBurc_Click;
            // 
            // btnTarot
            // 
            btnTarot.BackColor = Color.WhiteSmoke;
            btnTarot.Location = new Point(263, 167);
            btnTarot.Name = "btnTarot";
            btnTarot.Size = new Size(175, 25);
            btnTarot.TabIndex = 2;
            btnTarot.Text = "Tarot Falı";
            btnTarot.UseVisualStyleBackColor = false;
            btnTarot.Click += btnTarot_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.BackColor = Color.WhiteSmoke;
            btnAdmin.Location = new Point(263, 230);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(175, 25);
            btnAdmin.TabIndex = 3;
            btnAdmin.Text = "Admin Paneli";
            btnAdmin.UseVisualStyleBackColor = false;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // btnCikis
            // 
            btnCikis.BackColor = Color.WhiteSmoke;
            btnCikis.Location = new Point(303, 285);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(94, 25);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = false;
            btnCikis.Click += btnCikis_Click;
            // 
            // FormIslemSec
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnCikis);
            Controls.Add(btnAdmin);
            Controls.Add(btnTarot);
            Controls.Add(btnGunlukBurc);
            Controls.Add(lblBaslik);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormIslemSec";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormIslemSec";
            Load += FormIslemSec_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Button btnGunlukBurc;
        private Button btnTarot;
        private Button btnAdmin;
        private Button btnCikis;
    }
}