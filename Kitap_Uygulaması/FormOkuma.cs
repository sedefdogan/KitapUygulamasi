using System;
using System.Collections;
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
    public partial class FormOkuma : Form
    {
        public FormOkuma()
        {
            InitializeComponent();
        }
        int bolumID;
        int kitapID;
        public FormOkuma(int kitapId, int bolumID)
        {
            InitializeComponent();
            this.kitapID = kitapId; // doğru kitap ID’yi al
            this.bolumID = bolumID;
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void FormOkuma_Load(object sender, EventArgs e)
        {
          /*  using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT BolumMetni FROM kitap_bolum WHERE BolumID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bolumID);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    //richTextBox1.Rtf = dr["BolumMetni"].ToString();
                    richTextBox1.Text = dr["BolumMetni"].ToString();
                }
            }*/
            
            
            if (bolumID > 0)
            {
                
                // Seçilen bölümün metnini hemen getir
                GetBolumDetay(bolumID);
            }
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "UPDATE kitap_bolum SET okunma_sayisi = ISNULL(okunma_sayisi,0) + 1 WHERE BolumID = @bolumID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bolumID", bolumID);

                conn.Open();              // 🔹 Bağlantıyı aç
                cmd.ExecuteNonQuery();    // 🔹 Sorguyu çalıştır
            }
            BolumleriYukle(kitapID);
            
        }
  
        private void GetBolumDetay(int bolumID)
        {   
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = @"
            SELECT b.BolumAdi, b.BolumMetni, y.kitap_yazar , y.kitap_ad
            FROM kitap_bolum b
            INNER JOIN yazar_kitap y ON b.KitapID = y.ID
            WHERE b.BolumID = @bolumID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bolumID", bolumID);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    label1.Text = dr["kitap_ad"].ToString();
                    richTextBox1.Rtf = dr["BolumMetni"].ToString();
                    label2.Text = dr["kitap_yazar"].ToString() ;
                    label3.Text = dr["BolumAdi"].ToString();
                    BolumOkunduYap(bolumID);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Visible = !flowLayoutPanel1.Visible; // Aç/kapa mantığı
        }
        int mevcutIndex = 0;
        List<int> bolumIDListesi = new List<int>();
        private void BolumleriYukle(int kitapID)
        {
            flowLayoutPanel1.Controls.Clear();
            bolumIDListesi.Clear();
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT BolumID, BolumAdi FROM kitap_bolum WHERE KitapID=@kitapID ORDER BY BolumID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kitapID", kitapID);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int bolumID = Convert.ToInt32(dr["BolumID"]);
                    bolumIDListesi.Add(bolumID); // 🔹 Listeye ekle
                    Button bolumBtn = new Button();
                    bolumBtn.Text = dr["BolumAdi"].ToString();
                    bolumBtn.Tag = dr["BolumID"];
                    bolumBtn.Width = 200;
                    bolumBtn.Click += (s, e) =>
                    {
                        mevcutIndex = bolumIDListesi.IndexOf(bolumID);
                        GetBolumDetay(bolumID);
                    };
                    flowLayoutPanel1.Controls.Add(bolumBtn);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (mevcutIndex < bolumIDListesi.Count - 1)
            {
                mevcutIndex++;
                int sonrakiBolumID = bolumIDListesi[mevcutIndex];
                GetBolumDetay(sonrakiBolumID);
            }
            else
            {
                MessageBox.Show("Son bölümdesin 🌸");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (mevcutIndex > 0)
            {
                mevcutIndex--;
                int oncekiBolumID = bolumIDListesi[mevcutIndex];
                GetBolumDetay(oncekiBolumID);
            }
            else
            {
                MessageBox.Show("İlk bölümdesin 🌸");
            }
        }

        private void BolumOkunduYap(int bolumID)
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "UPDATE kitap_bolum SET Okundu = 1 WHERE BolumID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bolumID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            label4.Text = "✔ Okundu";
            label4.ForeColor = Color.Green;
        }
    }
}
