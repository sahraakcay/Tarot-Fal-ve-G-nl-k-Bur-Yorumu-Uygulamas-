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
    public partial class FormUyeGirisYap : Form
    {
        public FormUyeGirisYap()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Path.Combine(Application.StartupPath, "kullanicilar.txt");

            try
            {

                if (!File.Exists(dosyaYolu))
                {

                    File.WriteAllText(dosyaYolu, "", System.Text.Encoding.UTF8);
                }


                string[] kullanicilar = File.ReadAllLines(dosyaYolu);
                bool girisBasarili = false;

                foreach (string satir in kullanicilar)
                {
                    if (string.IsNullOrWhiteSpace(satir)) continue;

                    string[] parcalar = satir.Split(',');
                    if (parcalar.Length >= 2)
                    {

                        if (parcalar[0].Trim() == txtKullanici.Text.Trim() &&
                            parcalar[1].Trim() == txtSifre.Text.Trim())
                        {
                            girisBasarili = true;
                            break;
                        }
                    }
                }


                if (girisBasarili)
                {
                    FormIslemSec islemSec = new FormIslemSec("uye");
                    islemSec.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre! Lütfen tekrar deneyiniz.");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Sistem hatası: " + ex.Message);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            Form1 anaForm = new Form1();
            anaForm.Show();
            this.Close();
        }

        private void FormUyeGirisYap_Load(object sender, EventArgs e)
        {

        }
    }
}
