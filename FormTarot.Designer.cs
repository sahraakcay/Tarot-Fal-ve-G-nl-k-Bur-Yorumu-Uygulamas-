namespace TarotFalDönemSonuProje
{
    partial class FormTarot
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
            btnFalBak = new Button();
            lblFal = new Label();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(100, 113);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(80, 17);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Tarot Falın;";
            // 
            // btnFalBak
            // 
            btnFalBak.BackColor = Color.WhiteSmoke;
            btnFalBak.Location = new Point(100, 69);
            btnFalBak.Name = "btnFalBak";
            btnFalBak.Size = new Size(94, 25);
            btnFalBak.TabIndex = 1;
            btnFalBak.Text = "Fal Bak";
            btnFalBak.UseVisualStyleBackColor = false;
            btnFalBak.Click += btnFalBak_Click;
            // 
            // lblFal
            // 
            lblFal.AutoSize = true;
            lblFal.Location = new Point(100, 160);
            lblFal.Name = "lblFal";
            lblFal.Size = new Size(0, 17);
            lblFal.TabIndex = 2;
            // 
            // btnGeri
            // 
            btnGeri.BackColor = Color.WhiteSmoke;
            btnGeri.Location = new Point(100, 241);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 3;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += button1_Click;
            // 
            // FormTarot
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(lblFal);
            Controls.Add(btnFalBak);
            Controls.Add(lblBaslik);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormTarot";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormTarot";
            Load += FormTarot_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Button btnFalBak;
        private Label lblFal;
        private Button btnGeri;
    }
}