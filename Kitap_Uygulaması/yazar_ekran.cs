using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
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
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kitap_Uygulaması
{
    public partial class yazar_ekran : Form
    {
        public yazar_ekran()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        public string kullaniciAdi;

        public yazar_ekran(string yazarKullaniciAdi)
        {
            InitializeComponent();
            kullaniciAdi = yazarKullaniciAdi;
            adToolStripMenuItem1.Text = kullaniciAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from yazar_uye where kadi=@kadi", baglanti);
            komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
            SqlDataReader oku = komut.ExecuteReader();

            baglanti.Close();
            
        }

        

        private void yazar_ekran_Load(object sender, EventArgs e)
        {
            ToplamOkunmaGoster();
            KitapSayisiniGetir();
            ProfilResmiGetir();
            YazarAdiniGetir();
            KitaplariGetir();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            kitap_yaz frm = new kitap_yaz(kullaniciAdi);
            frm.ShowDialog();
            
        }

    

        private void bilgilerimToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            yazar_bilgileri frm1 = new yazar_bilgileri(kullaniciAdi);
            frm1.KAdi = kullaniciAdi;
            frm1.ShowDialog();
        }

        private void yardımToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void güvenliÇıkışToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Çıkmak istiyormusunuz", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cikis == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {

                MessageBox.Show("Çıkış iptal edildi");
            }
        }

        

        private void adToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
        
        private void bilgilerimToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            yazar_bilgileri frm1 = new yazar_bilgileri(kullaniciAdi);
            frm1.KAdi = kullaniciAdi;
            frm1.ShowDialog();
        }

        private void güvenliÇıkışToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {

            DialogResult cikis = new DialogResult();
            cikis = MessageBox.Show("Çıkmak istiyor musunuz", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cikis == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {

                MessageBox.Show("Çıkış iptal edildi");
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ToplamOkunmaGoster()
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = @"SELECT SUM(b.okunma_sayisi)
                         FROM kitap_bolum b
                         INNER JOIN yazar_kitap k ON b.kitapID = k.ID
                         WHERE k.kitap_yazar = @yazar";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@yazar", kullaniciAdi);

                conn.Open();
                object result = cmd.ExecuteScalar();

                int toplamOkunma = (result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                lblToplamOkunma.Text = "Toplam Okunma: " + toplamOkunma.ToString();
            }
        }

        private void KitapSayisiniGetir()
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT COUNT(*) FROM yazar_kitap WHERE kitap_yazar=@yazar";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@yazar", kullaniciAdi);

                conn.Open();
                int kitapSayisi = Convert.ToInt32(cmd.ExecuteScalar());
                label3.Text = "Kitap Sayısı: " + kitapSayisi.ToString();
                conn.Close();
            }
        }

        private  void ProfilResmiGetir()
        {
            using (SqlConnection con = new SqlConnection(baglantidizesi))
            {
                con.Open();

                SqlCommand komut = new SqlCommand(
                    "SELECT pfoto FROM yazar_uye WHERE id=@id", con);

                komut.Parameters.AddWithValue("@id", yazar_giris.kullaniciID);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    if (dr["pfoto"] != DBNull.Value)
                    {
                        byte[] resim = (byte[])dr["pfoto"];
                        using (MemoryStream ms = new MemoryStream(resim))
                        {
                            pictureBox1.Image = System.Drawing.Image.FromStream(ms);
                            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                        }
                    }
                    else
                    {
                        pictureBox1.Image = null; // Varsayılan resim koyabilirsin
                    }
                }
            }
        }

        private void YazarAdiniGetir()
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT kadi FROM yazar_uye WHERE id=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", yazar_giris.kullaniciID);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    label1.Text = "Yazar: " + dr["kadi"].ToString();
                }
            }
        }

        private void KitaplariGetir()
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = @"SELECT ID, kitap_ad, kitap_turu, okunma_sayisi, kitap_kapagi
                         FROM yazar_kitap
                         WHERE kitap_yazar=@yazar";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@yazar", kullaniciAdi);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                // Görsel ayarlar
                dataGridView1.Columns["ID"].HeaderText = "Kitap ID";
                dataGridView1.Columns["kitap_ad"].HeaderText = "Kitap Adı";
                dataGridView1.Columns["kitap_turu"].HeaderText = "Tür";
                dataGridView1.Columns["okunma_sayisi"].HeaderText = "Okunma Sayısı";
                dataGridView1.Columns["kitap_kapagi"].HeaderText = "Kapak";
            }
        }

     
    }
}
