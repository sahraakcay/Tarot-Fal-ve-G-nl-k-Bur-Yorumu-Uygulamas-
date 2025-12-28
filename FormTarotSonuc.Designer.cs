namespace TarotFalDönemSonuProje
{
    partial class FormTarotSonuc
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
            lblSonuc = new Label();
            SuspendLayout();
            // 
            // lblSonuc
            // 
            lblSonuc.Location = new Point(54, 100);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(456, 126);
            lblSonuc.TabIndex = 0;
            lblSonuc.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormTarotSonuc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSonuc);
            Name = "FormTarotSonuc";
            Text = "FormTarotSonuc";
            ResumeLayout(false);
        }

        #endregion

        private Label lblSonuc;
    }
}