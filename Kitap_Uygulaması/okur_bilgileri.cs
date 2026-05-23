using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kitap_Uygulaması
{
    public partial class okur_bilgileri : Form
    {
        public okur_bilgileri()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        public okur_bilgileri(string kullaniciAdi)
        {
            KAdi = kullaniciAdi;
            InitializeComponent();
        }
        public string KAdi;
        public string kullaniciAdi;
        private void okur_bilgileri_Load(object sender, EventArgs e)
        {
            label1.Text = KAdi;
            GosterProfilFoto(KAdi);
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from okur_uye where Kadi=@Kadi", baglanti);
            komut.Parameters.AddWithValue("@Kadi", KAdi);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                label2.Text = oku[2].ToString() + " ";
                label3.Text = oku[3].ToString() + " ";
            }
            baglanti.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = KAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from okur_uye where Kadi=@Kadi", baglanti);
            komut.Parameters.AddWithValue("@Kadi", KAdi);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                label2.Text = oku[2].ToString() + " ";
                label6.Text = oku[3].ToString() + " ";
            }
            baglanti.Close();
            okur_blg_dzn frm = new okur_blg_dzn(KAdi);
            frm.ShowDialog();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string kullaniciAdi = KAdi; // Kullanıcı adını aldık
                string FotoPath = openFileDialog1.FileName; // Seçilen dosyanın yolu

                // Profil fotoğrafını veritabanına kaydetme
                KaydetProfilFoto(kullaniciAdi, FotoPath);

                // Profil fotoğrafını gösterme
                GosterProfilFoto(kullaniciAdi);
            }
        }
        private void KaydetProfilFoto(string kullaniciAdi, string fotoYolu)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE okur_uye SET foto = @foto WHERE Kadi = @Kadi", baglanti);
                komut.Parameters.AddWithValue("@Kadi", kullaniciAdi);

                // Fotoğrafı byte dizisine dönüştürme
                byte[] fotoBytes = File.ReadAllBytes(fotoYolu);
                komut.Parameters.AddWithValue("@foto", fotoBytes);
                komut.ExecuteNonQuery();
            }
        }
        private void GosterProfilFoto(string kullaniciAdi)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT foto FROM okur_uye WHERE Kadi = @Kadi", baglanti);
                komut.Parameters.AddWithValue("@Kadi", kullaniciAdi);

                // Profil fotoğrafını veritabanından alıp, PictureBox kontrolüne gösterme
                object result = komut.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    byte[] fotoBytes = (byte[])result;
                    using (MemoryStream ms = new MemoryStream(fotoBytes))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    // Profil fotoğrafı bulunamadığında veya boş olduğunda bir varsayılan fotoğraf gösterilebilir
                    // Örneğin, bir varsayılan fotoğraf yükleyebilir veya PictureBox'ı boş bırakabilirsiniz
                    pictureBox1.Image = null; // PictureBox'ı temizle
                                              // veya
                                              // pictureBox1.Image = Properties.Resources.DefaultProfileImage; // Varsayılan bir profil fotoğrafı yükleyebilirsiniz
                }
            }
        }

    }
}
