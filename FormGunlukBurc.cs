using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TarotFalDönemSonuProjeSinif;

namespace TarotFalDönemSonuProje
{
    public partial class FormGunlukBurc : Form
    {
        public FormGunlukBurc()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnYorum_Click(object sender, EventArgs e)
        {
            if (cmbBurc.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir burç seçiniz.");
                return;
            }
            string secilenBurc = cmbBurc.SelectedItem.ToString();

            BurcYorumlari burcYorum = new BurcYorumlari();
            lblYorum.Text = burcYorum.YorumGetir(secilenBurc);

        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            Form1 anaForm = new Form1();
            anaForm.Show();
            this.Close();
        }

        private void FormGunlukBurc_Load(object sender, EventArgs e)
        {

        }
    }
}
