namespace TarotFalDönemSonuProje
{
    partial class FormAdminPanel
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
            button1 = new Button();
            cmbBurc = new ComboBox();
            txtYorum = new TextBox();
            btnKaydet = new Button();
            btnGeri = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 60);
            label1.Name = "label1";
            label1.Size = new Size(90, 17);
            label1.TabIndex = 0;
            label1.Text = "Admin Paneli";
            // 
            // button1
            // 
            button1.BackColor = Color.WhiteSmoke;
            button1.Location = new Point(450, 110);
            button1.Name = "button1";
            button1.Size = new Size(222, 24);
            button1.TabIndex = 1;
            button1.Text = "Tarot Yorumlarını Düzenle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // cmbBurc
            // 
            cmbBurc.BackColor = Color.WhiteSmoke;
            cmbBurc.FormattingEnabled = true;
            cmbBurc.Items.AddRange(new object[] { "Koç", "Boğa", "İkizler", "Yengeç", "Aslan", "Başak", "Terazi", "Akrep", "Yay", "Oğlak", "Kova", "Balık" });
            cmbBurc.Location = new Point(57, 110);
            cmbBurc.Name = "cmbBurc";
            cmbBurc.Size = new Size(224, 25);
            cmbBurc.TabIndex = 2;
            // 
            // txtYorum
            // 
            txtYorum.BackColor = Color.WhiteSmoke;
            txtYorum.Location = new Point(59, 159);
            txtYorum.Multiline = true;
            txtYorum.Name = "txtYorum";
            txtYorum.Size = new Size(222, 94);
            txtYorum.TabIndex = 3;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.WhiteSmoke;
            btnKaydet.Location = new Point(111, 289);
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
            btnGeri.Location = new Point(498, 289);
            btnGeri.Name = "btnGeri";
            btnGeri.Size = new Size(94, 25);
            btnGeri.TabIndex = 5;
            btnGeri.Text = "Geri";
            btnGeri.UseVisualStyleBackColor = false;
            btnGeri.Click += button2_Click;
            // 
            // FormAdminPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(800, 382);
            Controls.Add(btnGeri);
            Controls.Add(btnKaydet);
            Controls.Add(txtYorum);
            Controls.Add(cmbBurc);
            Controls.Add(button1);
            Controls.Add(label1);
            Font = new Font("Microsoft Sans Serif", 8.25F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAdminPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormAdminPanel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private ComboBox cmbBurc;
        private TextBox txtYorum;
        private Button btnKaydet;
        private Button btnGeri;
    }
}