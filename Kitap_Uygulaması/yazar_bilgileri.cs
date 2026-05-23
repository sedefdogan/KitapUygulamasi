using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Windows.Controls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Button = System.Windows.Forms.Button;



namespace Kitap_Uygulaması
{
    public partial class yazar_bilgileri : Form
    {
        public yazar_bilgileri()
        {
            InitializeComponent();

        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void VerileriYukle()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM yazar_kitap", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }


        public yazar_bilgileri(string kullaniciAdi)
        {
            KAdi = kullaniciAdi;
            InitializeComponent();

        }
       
        public string KAdi;
        public string kullaniciAdi;

        private void yazar_bilgileri_Load(object sender, EventArgs e)
        {

            label1.Text = KAdi;

            // Kullanıcı bilgilerini çek
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM yazar_uye WHERE kadi=@kadi", baglanti);
                komut.Parameters.AddWithValue("@kadi", KAdi);
                SqlDataReader oku = komut.ExecuteReader();
                while (oku.Read())
                {
                    label2.Text = oku["sifre"].ToString();
                    label6.Text = oku["email"].ToString();
                }
                baglanti.Close();
            }

            // Kitapları getir
            KitaplariGetir(KAdi);

            // Fotoğrafı çek
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komutFoto = new SqlCommand("SELECT pfoto FROM yazar_uye WHERE kadi=@kadi", baglanti);
                komutFoto.Parameters.AddWithValue("@kadi", KAdi);

                object veri = komutFoto.ExecuteScalar();
                if (veri != DBNull.Value && veri != null)
                {
                    byte[] fotobytes = (byte[])veri;
                    using (MemoryStream ms = new MemoryStream(fotobytes))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                baglanti.Close ();
            }

            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
        }


        private void KitaplariGetir(string kadi)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                       "SELECT ID, kitap_ad, kitap_turu, bolum_adi, kitap_kapagi FROM yazar_kitap WHERE kitap_yazar=@kadi", baglanti);

                da.SelectCommand.Parameters.AddWithValue("@kadi", kadi);

                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    if (row["kitap_kapagi"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])row["kitap_kapagi"];
                        
                    }
                }

                dataGridView1.DataSource = dt;

                baglanti.Close();
            }
        }
              


        private void button1_Click_1(object sender, EventArgs e)
        {
            Button btn = (sender as Button);//hangi buttuna tıklandığını öğreniyoruz.
            btn.BackColor = Color.Red;//Tıklanan şıkkın rengini sarı yapıyoruz
            Application.DoEvents();//Thread'den dolayı donmayı önlemek için
            Thread.Sleep(400);//Sarı renk 400 milisaniye gözükcak
            Application.Exit();

        }

        private void button3_Click(object sender, EventArgs e)
        {

            label1.Text = KAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from yazar_uye where Kadi=@Kadi", baglanti);
            komut.Parameters.AddWithValue("@Kadi", KAdi);
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                label2.Text = oku[2].ToString() + " ";
                label6.Text = oku[3].ToString() + " ";
            }
            baglanti.Close();
            yazar_blg_dzn frm = new yazar_blg_dzn(KAdi);
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string profilFotoPath = openFileDialog1.FileName;
                KaydetProfilFoto(KAdi, profilFotoPath); // sadece iki parametre
            }


        }

        private void KaydetProfilFoto(string kullaniciAdi, string fotoYolu)
        {
            // 1. Fotoğrafı veritabanına kaydet/güncelle
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "UPDATE yazar_uye SET pfoto=@pfoto WHERE kadi=@kadi", baglanti);

                komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                byte[] fotoBytes = File.ReadAllBytes(fotoYolu);
                komut.Parameters.AddWithValue("@pfoto", fotoBytes);

                int sonuc = komut.ExecuteNonQuery();
                if (sonuc == 0)
                {
                    MessageBox.Show("Fotoğraf güncellenmedi, kullanıcı bulunamadı.");
                    return;
                }
            }

            // 2. Eski resmi serbest bırak
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            // 3. Yeni resmi veritabanından çek ve göster
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                     "SELECT pfoto FROM yazar_uye WHERE kadi=@kadi", baglanti);
                komut.Parameters.AddWithValue("@kadi", kullaniciAdi);

                object veri = komut.ExecuteScalar();
                if (veri != DBNull.Value && veri != null)
                {
                    byte[] fotobytes = (byte[])veri;
                    using (MemoryStream ms = new MemoryStream(fotobytes))
                    {
                        //pictureBox1.Image = Image.FromStream(ms);
                        Image img = Image.FromStream(ms);
                        pictureBox1.Image = (Image)img.Clone();
                        img.Dispose();
                    }
                }

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            this.Hide();

        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

                string kitapAd = dataGridView1.CurrentRow.Cells["kitap_ad"].Value.ToString();
                string kitapTur = dataGridView1.CurrentRow.Cells["kitap_turu"].Value.ToString();
                string bolumAdi = dataGridView1.CurrentRow.Cells["bolum_adi"].Value.ToString();

                using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
                {

                    baglanti.Open();


                    SqlCommand komut = new SqlCommand(
                    "UPDATE yazar_kitap SET kitap_ad=@ad, kitap_turu=@tur, bolum_adi=@bolum WHERE ID=@id",
                    baglanti);

                    komut.Parameters.AddWithValue("@ad", kitapAd);
                    komut.Parameters.AddWithValue("@tur", kitapTur);
                    komut.Parameters.AddWithValue("@bolum", bolumAdi);
                    komut.Parameters.AddWithValue("@id", id);


                    komut.ExecuteNonQuery();

                }
            }

            
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "kitap_kapagi" && e.Value != null && e.Value is byte[])
            {
                byte[] imgBytes = (byte[])e.Value;
                using (MemoryStream ms = new MemoryStream(imgBytes))
                {
                    e.Value = Image.FromStream(ms);
                }
            }
        }       

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                string kitapAd = dataGridView1.CurrentRow.Cells["kitap_ad"].Value.ToString();
                string kitapTur = dataGridView1.CurrentRow.Cells["kitap_turu"].Value.ToString();
                string bolumAd = dataGridView1.CurrentRow.Cells["bolum_adi"].Value.ToString();

                using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand(
                        "UPDATE yazar_kitap SET kitap_ad=@ad, kitap_turu=@tur, bolum_adi=@bolum WHERE ID=@id",
                        baglanti);

                    komut.Parameters.AddWithValue("@ad", kitapAd);
                    komut.Parameters.AddWithValue("@tur", kitapTur);
                    komut.Parameters.AddWithValue("@bolum", bolumAd);
                    komut.Parameters.AddWithValue("@id", id); 

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Kitap bilgisi güncellendi!");
                VerileriYukle(); // DataGridView'i yeniden doldur


            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek kitabı seçin!");
                return;
            }

            int seciliID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            DialogResult sonuc = MessageBox.Show("Silmek istediğine emin misin?",
                                                 "Uyarı",
                                                 MessageBoxButtons.YesNo);

            if (sonuc == DialogResult.Yes)
            {
                using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
                {
                    baglanti.Open();

                    SqlCommand komut = new SqlCommand(
                    "DELETE FROM yazar_kitap WHERE ID=@id", baglanti);

                    komut.Parameters.AddWithValue("@id", seciliID);

                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Silindi!");
                KitaplariGetir(KAdi);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir kitap seçin!");
                return;
            }

            int kitapID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string fotoYolu = openFileDialog1.FileName;
                byte[] fotoBytes = File.ReadAllBytes(fotoYolu);

                using (SqlConnection conn = new SqlConnection(baglantidizesi))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE yazar_kitap SET kitap_kapagi=@kapak WHERE ID=@id", conn);
                    cmd.Parameters.AddWithValue("@kapak", fotoBytes);
                    cmd.Parameters.AddWithValue("@id", kitapID);
                    cmd.ExecuteNonQuery();
                }

                using (MemoryStream ms = new MemoryStream(fotoBytes))
                {
                    dataGridView1.CurrentRow.Cells["kitap_kapagi"].Value = Image.FromStream(ms);
                }

                MessageBox.Show("Kapak fotoğrafı güncellendi!");
            }
            else
            {
                MessageBox.Show("Herhangi bir dosya seçilmedi!");
            }
        }
    }
}
