using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;

namespace Kitap_Uygulaması
{
    public partial class yazar_giris : Form
    {
        public static int kullaniciID;
        public yazar_giris()
        {
            InitializeComponent();
        }
       
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void yazar_giris_Load(object sender, EventArgs e)
        {
                    
                    textBox2.PasswordChar = '*';

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("kullanıcı Adı vaya Şifre Boş kallamaz!!!");
                return;
            }
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT * FROM yazar_uye WHERE kadi=@kadi and sifre=@sifre", baglanti);   
            komut.Parameters.AddWithValue("@kadi", textBox1.Text);
            komut.Parameters.AddWithValue("@sifre", textBox2.Text);
            SqlDataReader tablokuyucu = komut.ExecuteReader();

            if (tablokuyucu.Read())
            {
                kullaniciID = Convert.ToInt32(tablokuyucu["id"]);

                MessageBox.Show("Giriş Başarılı");
                yazar_ekran frm1 = new yazar_ekran(textBox1.Text);

                frm1.ShowDialog();
            }

            else
            {
                MessageBox.Show("Yanlış Kullanıcı adı veya şifre");
            }

            
            
            baglanti.Close();
            
        }



        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            yazar_kayit frm = new yazar_kayit();
            frm.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Button btn = (sender as Button);//hangi buttuna tıklandığını öğreniyoruz.
            btn.BackColor = Color.Red;//Tıklanan şıkkın rengini sarı yapıyoruz
            Application.DoEvents();//Thread'den dolayı donmayı önlemek için
            Thread.Sleep(400);//Sarı renk 400 milisaniye gözükcak
           
            Application.Exit();

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            şifremi_unuttum frm = new şifremi_unuttum();
            frm.ShowDialog();
        }

    }
}
