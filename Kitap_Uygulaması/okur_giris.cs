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
    public partial class okur_giris : Form
    {
        public okur_giris()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void okur_giris_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                if (String.IsNullOrWhiteSpace(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("kullanıcı Adı vaya Şifre Boş kallamaz!!!");
                    return;
                }
                SqlConnection baglanti = new SqlConnection(baglantidizesi);
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM okur_uye WHERE kadi=@kadi and sifre=@sifre", baglanti);
                komut.Parameters.AddWithValue("@kadi", textBox1.Text);
                komut.Parameters.AddWithValue("@sifre", textBox2.Text);
                SqlDataReader tablokuyucu = komut.ExecuteReader();

                if (tablokuyucu.Read())
                {

                    MessageBox.Show("Giriş Başarılı");
                    okur_ekran frm1 = new okur_ekran(textBox1.Text);

                    frm1.ShowDialog();
                }

                else
                {
                    MessageBox.Show("Yanlış Kullanıcı adı veya şifre");
                }



                baglanti.Close();

            }
        }


        


        private void textBox1_TextChanged(object sender, EventArgs e)
        { }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            okur_kayit frm= new okur_kayit();
            frm.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            şifremi_unuttum frm = new şifremi_unuttum();
            frm.ShowDialog();
        }
    }
}
