using AxAcroPDFLib;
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
    public partial class okur_ekran : Form
    {

        int kitapID;
        int aktifOkuyucuID;
        public okur_ekran()
        {
            InitializeComponent();
        }

        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        public string kullaniciAdi;
        public okur_ekran(string okurKullaniciAdi)
        {
            InitializeComponent();
            kullaniciAdi = okurKullaniciAdi;
            adToolStripMenuItem.Text = kullaniciAdi;
            SqlConnection baglanti = new SqlConnection(baglantidizesi);
            baglanti.Open();
            SqlCommand komut = new SqlCommand("select * from okur_uye where Kadi=@Kadi", baglanti);
            komut.Parameters.AddWithValue("@Kadi", kullaniciAdi);
            SqlDataReader oku = komut.ExecuteReader();
            baglanti.Close();

        }
        private void okur_ekran_Load(object sender, EventArgs e)
        {
            string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";


            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT ID, kitap_ad, kitap_yazar, kitap_turu FROM yazar_kitap";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

               ;
                while (dr.Read())
                {
                   
                }
            }
            KitaplariYukle();
        }

        private void bilgilerimToolStripMenuItem_Click(object sender, EventArgs e)
        {
            okur_bilgileri frm1 = new okur_bilgileri(kullaniciAdi);
            frm1.KAdi = kullaniciAdi;
            frm1.ShowDialog();
        }

        private void güvenliÇıkışToolStripMenuItem_Click(object sender, EventArgs e)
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

       
        
        private void KitaplariYukle()
        {
            flowLayoutPanel1.Controls.Clear();

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT ID, kitap_ad, kitap_yazar , kitap_kapagi FROM yazar_kitap";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Panel kitapPanel = new Panel();
                    kitapPanel.Width = 150;
                    kitapPanel.Height = 220;
                    kitapPanel.Margin = new Padding(10);

                    PictureBox kapak = new PictureBox();
                    kapak.Dock = DockStyle.Top;
                    kapak.Height = 120;
                    kapak.SizeMode = PictureBoxSizeMode.StretchImage;
                    if (dr["kitap_kapagi"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])dr["kitap_kapagi"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            kapak.Image = Image.FromStream(ms);
                        }
                    }

                    Label lblAd = new Label();
                    lblAd.Text = dr["kitap_ad"].ToString();
                    lblAd.Dock = DockStyle.Top;
                    lblAd.TextAlign = ContentAlignment.MiddleCenter;
                    lblAd.ForeColor = Color.White;

                    Label lblYazar = new Label();
                    lblYazar.Text = dr["kitap_yazar"].ToString();
                    lblYazar.Dock = DockStyle.Bottom;
                    lblYazar.TextAlign = ContentAlignment.MiddleCenter;
                    lblYazar.ForeColor = Color.White;

                    Button btnOku = new Button();
                    btnOku.Text = "Oku";
                    btnOku.Dock = DockStyle.Bottom;
                    btnOku.Tag = dr["ID"];
                    btnOku.ForeColor = Color.White;
                    btnOku.Click += (s, ev) =>
                    {
                        int kitapID = (int)((Button)s).Tag;
                        FormBolumler frm = new FormBolumler(kitapID);
                        frm.Show();
                    };
                    kitapPanel.Controls.Add(kapak);
                    kitapPanel.Controls.Add(lblAd);
                    kitapPanel.Controls.Add(lblYazar);
                    kitapPanel.Controls.Add(btnOku);


                    flowLayoutPanel1.Controls.Add(kitapPanel);

                    Button btnFavori = new Button();
                    btnFavori.Text = "Favori";
                    btnFavori.Dock = DockStyle.Bottom;
                    btnFavori.Tag = dr["ID"]; // Kitap ID
                    btnFavori.ForeColor = Color.White;

                    btnFavori.Click += (s, ev) =>
                    {
                        int kitapID = (int)((Button)s).Tag;
                        int okuyucuID = aktifOkuyucuID; // giriş yapan okuyucunun ID’si

                        using (SqlConnection connn = new SqlConnection(baglantidizesi))
                        {
                            // Önce kontrol et
                            string kontrolQuery = "SELECT COUNT(*) FROM Favoriler WHERE OkuyucuID=@okuyucuID AND KitapID=@kitapID";
                            SqlCommand kontrolCmd = new SqlCommand(kontrolQuery, connn);
                            kontrolCmd.Parameters.AddWithValue("@okuyucuID", okuyucuID);
                            kontrolCmd.Parameters.AddWithValue("@kitapID", kitapID);

                            connn.Open();
                            int count = (int)kontrolCmd.ExecuteScalar();

                            if (count > 0)
                            {
                                MessageBox.Show("Bu kitap zaten favorilerde!");
                            }
                            else
                            {
                                string insertQuery = "INSERT INTO Favoriler (OkuyucuID, KitapID) VALUES (@okuyucuID, @kitapID)";
                                SqlCommand insertCmd = new SqlCommand(insertQuery, connn);
                                insertCmd.Parameters.AddWithValue("@okuyucuID", okuyucuID);
                                insertCmd.Parameters.AddWithValue("@kitapID", kitapID);
                                insertCmd.ExecuteNonQuery();

                                MessageBox.Show("Kitap favorilere eklendi!");
                            }
                        }
                    };

                    kitapPanel.Controls.Add(btnFavori);

                }
            }
        }

        private void favori_Click_1(object sender, EventArgs e)
        {
            FormFavoriler frm = new FormFavoriler(aktifOkuyucuID);
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormKitapAra frm = new FormKitapAra();
            frm.ShowDialog();
        }
    }
}


