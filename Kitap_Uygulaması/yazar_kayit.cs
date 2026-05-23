using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kitap_Uygulaması
{
    public partial class yazar_kayit : Form
    {
        public yazar_kayit()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Şifreler Eşit Olmalıdır");
            }
            else if (String.IsNullOrWhiteSpace(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text) || String.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Kullanıcı Adı, Şifre veya Email Boş bırakılamaz!!!");
            }
            else
            {
                SqlConnection baglanti = new SqlConnection(baglantidizesi);
                baglanti.Open();
                //Kullanıcı adının daha önce kayıtlı olp olmadığını kontrol eder
                SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM yazar_uye WHERE kadi = @kadi", baglanti);
                kontrolKomutu.Parameters.AddWithValue("@kadi", textBox1.Text);
                int existingUsersCount = (int)kontrolKomutu.ExecuteScalar();

                if (existingUsersCount > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut. Lütfen farklı bir kullanıcı adı seçin.");
                    baglanti.Close();
                    return;
                }
                //e mail adresinin doğru olup olmadığını kontrol eder
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                bool isValidEmail = Regex.IsMatch(textBox4.Text, emailPattern);
                if (!isValidEmail)
                {
                    MessageBox.Show("Lütfen geçerli bir email adresi girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    baglanti.Close();
                    return;
                }
                else
                {
                    // Email adresi doğru formatta ise, kullanıcıyı kaydedebilirsiniz.
                    
                     SqlCommand komut = new SqlCommand("INSERT INTO yazar_uye (kadi,sifre,email) VALUES(@kadi, @sifre, @email)");
                     komut.Parameters.AddWithValue("@kadi", textBox1.Text);
                     komut.Parameters.AddWithValue("@sifre", textBox2.Text);
                     komut.Parameters.AddWithValue("@email", textBox4.Text);
                     komut.Connection = baglanti;
                     int rowsAffected = komut.ExecuteNonQuery();
                     if (rowsAffected > 0)
                     {
                         MessageBox.Show("Kayıt başarılı");
                        yazar_giris frm = new yazar_giris();
                         frm.ShowDialog();
                        this.Hide();
                     }
                    else
                     {
                       MessageBox.Show("Kayıt yapılamadı");
                    }
                    baglanti.Close(); // Bağlantıyı kapatmayı unutmayın.

                }
            }
        }

        private void yazar_kayit_Load(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
            textBox3.PasswordChar = '*';
        }
    }
}
