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
    public partial class FormKayitOl : Form
    {
        public FormKayitOl()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string yol = "kullanicilar.txt";
            string veri = txtYeniKullanici.Text + "," + txtYeniSifre.Text;

            File.AppendAllLines(yol, new[] { veri });

            MessageBox.Show("Kayıt başarıyla tamamlandı! Artık giriş yapabilirsiniz.");
            this.Close();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            Form1 anaForm = new Form1();
            anaForm.Show();
            this.Close();
        }

        private void FormKayitOl_Load(object sender, EventArgs e)
        {

        }
    }
}
