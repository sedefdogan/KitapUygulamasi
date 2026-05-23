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
    public partial class FormFavoriler : Form
    {
        public FormFavoriler()
        {
            InitializeComponent();
        }
        int aktifOkuyucuID;
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void FormFavoriler_Load(object sender, EventArgs e)
        {
            

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = @"SELECT k.ID, k.kitap_ad, k.kitap_yazar, k.kitap_turu ,kitap_kapagi
                         FROM Favoriler f
                         INNER JOIN yazar_kitap k ON f.KitapID = k.ID
                         WHERE f.OkuyucuID = @okuyucuID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@okuyucuID", aktifOkuyucuID);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                flowLayoutPanel1.Controls.Clear();
                while (dr.Read())
                {
                    Panel kitapPanel = new Panel();
                    kitapPanel.Size = new Size(150, 220);
                    kitapPanel.BackColor = Color.WhiteSmoke;
                    kitapPanel.Margin = new Padding(10);

                    PictureBox kapak = new PictureBox();
                    kapak.Dock = DockStyle.Top;
                    kapak.Height = 80;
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
                    lblAd.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblAd.Location = new Point(10, 80);

                    Label lblYazar = new Label();
                    lblYazar.Text = "Yazar: " + dr["kitap_yazar"].ToString();
                    lblYazar.Location = new Point(10, 130);

                    Label lblTur = new Label();
                    lblTur.Text = "Tür: " + dr["kitap_turu"].ToString();
                    lblTur.Location = new Point(10, 110);

                    
                    Button btnOku = new Button();
                    btnOku.Text = "Okumaya Başla";
                    btnOku.Location = new Point(10, 160);
                    btnOku.BackColor = Color.Green;
                    btnOku.ForeColor = Color.White;
                    btnOku.Tag = dr["ID"];
                    btnOku.Size = new Size(63, 55);
                    btnOku.Click += BtnOku_Click;

                    kitapPanel.Controls.Add(lblAd);
                    kitapPanel.Controls.Add(lblYazar);
                    kitapPanel.Controls.Add(lblTur);

                    Button btnSil = new Button();
                    btnSil.Text = "Favoriden Çıkar";
                    btnSil.Location = new Point(80, 160);
                    btnSil.BackColor = Color.Red;
                    btnSil.ForeColor = Color.White;
                    btnSil.Tag = dr["ID"]; // Kitap ID
                    btnSil.Size = new Size(63, 55);

                    btnSil.Click += (s, ev) =>
                    {
                        int kitapID = (int)((Button)s).Tag;

                        using (SqlConnection connn = new SqlConnection(baglantidizesi))
                        {
                            string queryy = "DELETE FROM Favoriler WHERE OkuyucuID=@okuyucuID AND KitapID=@kitapID";
                            SqlCommand cmda = new SqlCommand(queryy, connn);
                            cmda.Parameters.AddWithValue("@okuyucuID", aktifOkuyucuID);
                            cmda.Parameters.AddWithValue("@kitapID", kitapID);

                            connn.Open();
                            cmda.ExecuteNonQuery();
                        }

                        MessageBox.Show("Kitap favorilerden çıkarıldı!");
                        FavoriKitaplariYukle(); // listeyi yenile
                    };



                    kitapPanel.Controls.Add(btnOku);
                    kitapPanel.Controls.Add(btnSil);
                    flowLayoutPanel1.Controls.Add(kitapPanel);
                    kitapPanel.Controls.Add(kapak);
                    
                }
            }

        }
        private void BtnOku_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int kitapID = Convert.ToInt32(btn.Tag);
            FormBolumler bolumForm = new FormBolumler(kitapID);
            bolumForm.Show();
        }

        int OkuyucuID;

        public FormFavoriler(int okuyucuID)
        {
         
        
            InitializeComponent();
            aktifOkuyucuID = okuyucuID; // burada değer atanıyor
        }
        private void FavoriKitaplariYukle()
        {
            flowLayoutPanel1.Controls.Clear();

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = @"SELECT k.ID, k.kitap_ad, k.kitap_yazar, k.kitap_turu 
                         FROM Favoriler f
                         INNER JOIN yazar_kitap k ON f.KitapID = k.ID
                         WHERE f.OkuyucuID = @okuyucuID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@okuyucuID", aktifOkuyucuID);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Panel kitapPanel = new Panel();
                    kitapPanel.Size = new Size(400, 240);
                    kitapPanel.BackColor = Color.WhiteSmoke;
                    kitapPanel.Margin = new Padding(10);

                    Label lblAd = new Label();
                    lblAd.Text = dr["kitap_ad"].ToString();
                    lblAd.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblAd.Location = new Point(110, 10);

                    Label lblYazar = new Label();
                    lblYazar.Text = "Yazar: " + dr["kitap_yazar"].ToString();
                    lblYazar.Location = new Point(110, 40);

                    Label lblTur = new Label();
                    lblTur.Text = "Tür: " + dr["kitap_turu"].ToString();
                    lblTur.Location = new Point(110, 70);

                    Button btnOku = new Button();
                    btnOku.Text = "Okumaya Başla";
                    btnOku.Location = new Point(110, 105);
                    btnOku.BackColor = Color.Green;
                    btnOku.ForeColor = Color.White;
                    btnOku.Tag = dr["ID"];
                    btnOku.Size = new Size(60, 40);
                    btnOku.Click += BtnOku_Click;

                    Button btnSil = new Button();
                    btnSil.Text = "Favoriden Çıkar";
                    btnSil.Location = new Point(200, 105);
                    btnSil.BackColor = Color.Red;
                    btnSil.ForeColor = Color.White;
                    btnSil.Tag = dr["ID"];
                    btnSil.Size = new Size(65, 55);

                    btnSil.Click += (s, ev) =>
                    {
                        int kitapID = (int)((Button)s).Tag;

                        using (SqlConnection connn = new SqlConnection(baglantidizesi))
                        {
                            string queryy = "DELETE FROM Favoriler WHERE OkuyucuID=@okuyucuID AND KitapID=@kitapID";
                            SqlCommand cmda = new SqlCommand(queryy, connn);
                            cmda.Parameters.AddWithValue("@okuyucuID", aktifOkuyucuID);
                            cmda.Parameters.AddWithValue("@kitapID", kitapID);

                            connn.Open();
                            cmda.ExecuteNonQuery();
                        }

                        MessageBox.Show("Kitap favorilerden çıkarıldı!");
                        FavoriKitaplariYukle(); // listeyi yeniden yükle
                    };

                    kitapPanel.Controls.Add(lblAd);
                    kitapPanel.Controls.Add(lblYazar);
                    kitapPanel.Controls.Add(lblTur);
                    kitapPanel.Controls.Add(btnOku);
                    kitapPanel.Controls.Add(btnSil);

                    flowLayoutPanel1.Controls.Add(kitapPanel);
                }
            }
        }
                
            
        
    }
    
}
