using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kitap_Uygulaması
{
    public partial class şifremi_unuttum : Form
    {
        public şifremi_unuttum()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private string YeniSifreUret(int uzunluk = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random rnd = new Random();
            return new string(Enumerable.Repeat(chars, uzunluk)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());
        }
        private void SifreyiGuncelle(string email, string yeniSifre)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();

                // Önce yazar_uye tablosunda ara
                SqlCommand komutYazar = new SqlCommand(
                    "UPDATE yazar_uye SET sifre=@sifre WHERE email=@mail", baglanti);
                komutYazar.Parameters.AddWithValue("@sifre", yeniSifre);
                komutYazar.Parameters.AddWithValue("@mail", email);
                int etkilenenYazar = komutYazar.ExecuteNonQuery();

                // Eğer yazar tablosunda yoksa okur_uye tablosunda dene
                if (etkilenenYazar == 0)
                {
                    SqlCommand komutOkur = new SqlCommand(
                        "UPDATE okur_uye SET sifre=@sifre WHERE email=@mail", baglanti);
                    komutOkur.Parameters.AddWithValue("@sifre", yeniSifre);
                    komutOkur.Parameters.AddWithValue("@mail", email);
                    komutOkur.ExecuteNonQuery();
                }
            }
        }
        private void MailGonder(string email, string yeniSifre)
        {
            MailMessage mesaj = new MailMessage();
            mesaj.From = new MailAddress("gulp7411@gmail.com"); // gönderen
            mesaj.To.Add(email); // alıcı
            mesaj.Subject = "Yeni Şifreniz";
            mesaj.Body = "Merhaba,\n\nYeni şifreniz: " + yeniSifre;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587); // SMTP ayarları
            smtp.Credentials = new NetworkCredential("gulp7411@gmail.com", "iczzhaqlysudlvul");
            smtp.EnableSsl = true;
            smtp.Send(mesaj);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text; // kullanıcıdan alınan e-posta
            string yeniSifre = YeniSifreUret(); 
            SifreyiGuncelle(email, yeniSifre);
            MailGonder(email, yeniSifre);

            MessageBox.Show("Yeni şifreniz e-posta adresinize gönderildi.");

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 frm = new Form1();
            frm.ShowDialog();
        }
    }
}
