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
    public partial class FormIslemSec : Form
    {
        string kullaniciTipi;
        public FormIslemSec(string tip)
        {
            InitializeComponent();
            kullaniciTipi = tip;
        }

        private void btnGunlukBurc_Click(object sender, EventArgs e)
        {
            FormGunlukBurc frm = new FormGunlukBurc();
            frm.Show();
        }

        private void btnTarot_Click(object sender, EventArgs e)
        {
            FormTarot frm = new FormTarot();
            frm.Show();
        }

        private void FormIslemSec_Load(object sender, EventArgs e)
        {
            if (kullaniciTipi == "misafir")
            {
                btnTarot.Enabled = false;
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormAdmin frm = new FormAdmin();
            frm.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult kontrol = MessageBox.Show("Oturumu kapatmak istediğinize emin misiniz?", "Çıkış", MessageBoxButtons.YesNo);
            if (kontrol == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Close();
            }
        }
    }
}
