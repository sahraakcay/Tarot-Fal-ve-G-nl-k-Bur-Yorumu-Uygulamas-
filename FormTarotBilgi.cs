using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TarotFalDönemSonuProje
{
    public partial class FormTarotBilgi : Form
    {
        public FormTarotBilgi()
        {
            InitializeComponent();
        }

        private void btnFalGor_Click(object sender, EventArgs e)
        {
            if (txtAd.Text == "" || cmbBurc.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            string ad = txtAd.Text;
            string burc = cmbBurc.SelectedItem.ToString();

            FormTarotSonuc frm = new FormTarotSonuc(ad, burc, "");
            frm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 anaForm = new Form1();
            anaForm.Show();
            this.Close();
        }

        private void FormTarotBilgi_Load(object sender, EventArgs e)
        {

        }
    }
}
