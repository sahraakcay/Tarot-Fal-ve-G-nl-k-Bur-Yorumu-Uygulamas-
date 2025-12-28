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
    public partial class FormTarotSonuc : Form
    {
        string ad;
        string burc;
        string falTuru;

        public FormTarotSonuc(string ad, string burc, string falTuru)
        {
            InitializeComponent();

            this.ad = ad;
            this.burc = burc;
            this.falTuru = falTuru;

            FalYorumla();
        }

        void FalYorumla()
        {
            IFal fal = new TarotFal();
            lblSonuc.Text = fal.YorumGetir(burc, ad);
        }
    }

}
