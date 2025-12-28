namespace TarotFalDönemSonuProje
{
    partial class FormAdmin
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
            comboBox1 = new ComboBox();
            txtYorum = new TextBox();
            btnKaydet = new Button();
            label1 = new Label();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.WhiteSmoke;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Koç", "Boğa", "İkizler", "Yengeç", "Aslan", "Başak", "Terazi", "Akrep", "Yay", "Oğlak", "Kova", "Balık", "" });
            comboBox1.Location = new Point(63, 88);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 25);
            comboBox1.TabIndex = 0;
            // 
            // txtYorum
            // 
            txtYorum.ForeColor = Color.Black;
            txtYorum.Location = new Point(63, 166);
            txtYorum.Multiline = true;
            txtYorum.Name = "txtYorum";
            txtYorum.Size = new Size(446, 30);
            txtYorum.TabIndex = 1;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(63, 239);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(151, 25);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Yorumu Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 133);
            label1.Name = "label1";
            label1.Size = new Size(162, 17);
            label1.TabIndex = 3;
            label1.Text = "Burç Yorumunu Düzenle";
            // 
            // btnGeri
            // 
            btnGeri.Location = new Point(83, 287);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 4;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = true;
            btnGeri.Click += button1_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(label1);
            Controls.Add(btnKaydet);
            Controls.Add(txtYorum);
            Controls.Add(comboBox1);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormAdmin";
            Load += FormAdmin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private TextBox txtYorum;
        private Button btnKaydet;
        private Label label1;
        private Button btnGeri;
    }
}