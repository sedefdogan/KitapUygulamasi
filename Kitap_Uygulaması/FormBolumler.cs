using System;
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
    public partial class FormBolumler : Form
    {
        int kitapID;
        public FormBolumler()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        public FormBolumler(int id)
        {
            InitializeComponent();
            kitapID = id; // gelen kitap ID’sini sakla
        }

        private void FormBolumler_Load(object sender, EventArgs e)
        {
          

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT BolumID, BolumAdi,okundu FROM kitap_bolum WHERE KitapID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", kitapID);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                listView1.Items.Clear(); // önce temizle
                while (dr.Read())
                {
                    // Bölüm adını göster, ID’yi Tag içine sakla
                    ListViewItem item = new ListViewItem(dr["BolumAdi"].ToString());
                    item.Tag = dr["BolumID"];
                    if (dr["Okundu"] != DBNull.Value && Convert.ToBoolean(dr["Okundu"]))
                    {
                        item.BackColor = Color.LightGreen;
                    }
                    listView1.Items.Add(item);
                    
                }
            }

            // Event bağla
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;

        
           
        }
        
        

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            // Tag içinde BolumID var
            int bolumID = Convert.ToInt32(listView1.SelectedItems[0].Tag);

            // kitapID zaten FormBolumler’in constructor’ından geliyor
            FormOkuma okumaForm = new FormOkuma(kitapID, bolumID);
            okumaForm.ShowDialog();

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "UPDATE kitap_bolum SET Okundu = 1 WHERE BolumID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", bolumID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            listView1.SelectedItems[0].BackColor = Color.LightGreen;
        }

        
       
    }
}
