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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TarotFalDönemSonuProje
{
    public partial class FormTarot : Form
    {
        public FormTarot()
        {
            InitializeComponent();
        }

        private void btnFalBak_Click(object sender, EventArgs e)
        {
            TarotFal fal = new TarotFal();
            lblFal.Text = fal.YorumGetir("yorumlar.txt");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 anaForm = new Form1();
            anaForm.Show();
            this.Close();
        }

        private void FormTarot_Load(object sender, EventArgs e)
        {

        }
    }
}
