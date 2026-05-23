using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kitap_Uygulaması
{
    public partial class yazar_blg_dzn : Form
    {
        public yazar_blg_dzn()
        {
             
            InitializeComponent();
        }
        public string KAdi;
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        public yazar_blg_dzn(string kullaniciAdi)
        {
            KAdi = kullaniciAdi;
            InitializeComponent();

            textBox1.Text = KAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from yazar_uye where kadi=@kadi", baglanti);
            komut.Parameters.AddWithValue("@kadi", KAdi);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                textBox2.Text = oku[2].ToString() + "";
                textBox3.Text = oku[3].ToString() + "";
            }
            baglanti.Close();
        }
        //string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        
       
     /*   private void yazar_blg_dzn_Load(object sender, EventArgs e)
        {
            textBox1.Text = KAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from yazar_uye where kadi=@kadi", baglanti);
            komut.Parameters.AddWithValue("@kadi", KAdi);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                textBox2.Text = oku["sifre"].ToString(); // Şifreyi al ve textBox2'ye yerleştir
                textBox3.Text = oku["email"].ToString(); // Email'i al ve textBox3'e yerleştir
            }
            baglanti.Close();
        }
     */
        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand();
            komut.Connection = baglanti;
            komut.CommandText = "UPDATE yazar_uye SET  sifre=@sifre, email=@email WHERE kadi=@kadi";
            komut.Parameters.AddWithValue("@kadi", textBox1.Text);
            komut.Parameters.AddWithValue("@sifre", textBox2.Text);
            komut.Parameters.AddWithValue("@email", textBox3.Text);
            komut.ExecuteNonQuery();
            MessageBox.Show("Bilgileriniz başarıyla güncellendi");
            baglanti.Close();


            yazar_giris frm = new yazar_giris();
            frm.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
