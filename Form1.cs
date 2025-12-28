namespace TarotFalDönemSonuProje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            FormIslemSec frm = new FormIslemSec("misafir");
            frm.Show();
            this.Hide();
        }

        private void btnUye_Click(object sender, EventArgs e)
        {
            FormUyeGirisYap git = new FormUyeGirisYap();
            git.Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormIslemSec frm = new FormIslemSec("admin");
            frm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormKayitOl kayitFormu = new FormKayitOl();
            kayitFormu.ShowDialog();
        }
    }
}

