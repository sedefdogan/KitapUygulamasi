using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kitap_Uygulaması
{
    public partial class okur_blg_dzn : Form
    {
        public okur_blg_dzn()
        {
            InitializeComponent();
        }
       
        private void okur_blg_dzn_Load(object sender, EventArgs e)
        {

        }
        public string KAdi;
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        public okur_blg_dzn(string kullaniciAdi)
        {
            KAdi = kullaniciAdi;
            InitializeComponent();

            textBox1.Text = KAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from okur_uye where Kadi=@Kadi", baglanti);
            komut.Parameters.AddWithValue("@Kadi", KAdi);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                textBox2.Text = oku[2].ToString() + "";
                textBox3.Text = oku[3].ToString() + "";
            }
            baglanti.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand();
            komut.Connection = baglanti;
            komut.CommandText = "UPDATE okur_uye SET  sifre=@sifre, email=@email WHERE Kadi=@Kadi";
            komut.Parameters.AddWithValue("@Kadi", textBox1.Text);
            komut.Parameters.AddWithValue("@sifre", textBox2.Text);
            komut.Parameters.AddWithValue("@email", textBox3.Text);
            komut.ExecuteNonQuery();
            MessageBox.Show("Bilgileriniz başarıyla güncellendi");
            baglanti.Close();
            

            yazar_giris frm = new yazar_giris();
            frm.Show();
            this.Hide();
        }
    }
}
