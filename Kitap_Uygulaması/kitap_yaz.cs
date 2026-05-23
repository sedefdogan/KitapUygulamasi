using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kitap_Uygulaması
{
    public partial class kitap_yaz : Form
    {
        private int recordid;

        public kitap_yaz(int id)
        {
            recordid = id;
            InitializeComponent();
        }
        public kitap_yaz(string kullaniciAdi)
        {
            InitializeComponent();
            comboBox1.Items.AddRange(new string[] { "Aksiyon", "Bilim Kurgu", "Fantastik", "Genel Kurgu", "Genç Kız Edebiyatı", "Gerilim", "Hayran Kurgu", "Korku", "Macera" });
            KAdi = kullaniciAdi;

        }

        public string KAdi;
        public string kullaniciAdi;

        private void kitap_yaz_Load(object sender, EventArgs e)
        {
            // Sadece giriş yapan yazarın kitaplarını listele
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ID, kitap_ad, kitap_yazar FROM yazar_kitap WHERE kitap_yazar=@yazar", baglanti);

                da.SelectCommand.Parameters.AddWithValue("@yazar", KAdi);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

            }




            // Fotoğrafı çek
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komutFoto = new SqlCommand("SELECT kitap_kapagi FROM yazar_kitap WHERE ID=@id", baglanti);
                komutFoto.Parameters.AddWithValue("@id", recordid);

                object veri = komutFoto.ExecuteScalar();
                if (veri != DBNull.Value && veri != null)
                {
                    byte[] fotobytes = (byte[])veri;
                    using (MemoryStream ms = new MemoryStream(fotobytes))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                baglanti.Close();
            }


            // Alternatif satır renkleri
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 255);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;

            // Seçili satır rengi
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(173, 216, 230);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Başlık stili
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Kenarlık ve grid çizgileri
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.GridColor = Color.LightGray;
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void button1_Click(object sender, EventArgs e)
        {


            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("INSERT INTO yazar_kitap(kitap_ad, kitap_yazar, kitap_turu) " +
                "VALUES(@kitap_ad, @kitap_yazar, @kitap_turu); SELECT SCOPE_IDENTITY();", baglanti);
            string secilenDeger = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(secilenDeger))
            {
                MessageBox.Show("Lütfen bir seçenek seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            komut.Parameters.AddWithValue("@kitap_ad", textBox1.Text);
            komut.Parameters.AddWithValue("@kitap_yazar", textBox2.Text);
            komut.Parameters.AddWithValue("@kitap_turu", secilenDeger);
            int insertedId = Convert.ToInt32(komut.ExecuteScalar());
            recordid = insertedId;
            MessageBox.Show("Kayıt Başarılı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string fotoYolu = openFileDialog1.FileName;
                KaydetProfilFoto(fotoYolu);   // yeni eklenen kitabın ID’si ile kaydedilecek
                GosterProfilFoto();           // ekranda gösterilecek
            }
            kitap_bölüm_yaz frm = new kitap_bölüm_yaz(insertedId);
            frm.ShowDialog();
            baglanti.Close();
        }





        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string profilFotoPath = openFileDialog1.FileName;

                if (!string.IsNullOrEmpty(profilFotoPath))
                {
                    KaydetProfilFoto(profilFotoPath);
                    GosterProfilFoto();
                }
                else
                {
                    MessageBox.Show("Dosya seçilmedi.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void KaydetProfilFoto(string fotoYolu)
        {
            if (recordid <= 0)
            {
                MessageBox.Show("Geçerli bir kitap seçilmedi.");
                return;
            }

            byte[] fotoBytes = File.ReadAllBytes(fotoYolu);

            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "UPDATE yazar_kitap SET kitap_kapagi=@kitap_kapagi WHERE ID=@id", baglanti);

                komut.Parameters.Add("@kitap_kapagi", SqlDbType.VarBinary).Value = fotoBytes;
                komut.Parameters.Add("@id", SqlDbType.Int).Value = recordid;

                int sonuc = komut.ExecuteNonQuery();
                if (sonuc > 0)
                {
                    MessageBox.Show("Fotoğraf başarıyla güncellendi.");
                }
                else
                {
                    MessageBox.Show("Fotoğraf güncellenemedi, ID eşleşmedi.");
                }
            }
        }

        private void GosterProfilFoto()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT kitap_kapagi FROM yazar_kitap WHERE ID = @id", baglanti);
                komut.Parameters.AddWithValue("@id", recordid);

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
                    pictureBox1.Image = null;
                }
            }
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            

            // Ardından bölüm yaz formunu aç
            kitap_bölüm_yaz frm = new kitap_bölüm_yaz(recordid);
            frm.ShowDialog();


        }

    


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBoxKitapAd.Text = row.Cells["kitap_ad"].Value.ToString();
                textBoxYazar.Text = row.Cells["kitap_yazar"].Value.ToString();
                recordid = Convert.ToInt32(row.Cells["ID"].Value); // Seçilen kitabın ID’si
            }
        }

        
    }
}
