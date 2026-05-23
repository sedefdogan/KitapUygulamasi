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
    public partial class FormKitapAra : Form
    {
        public FormKitapAra()
        {
            InitializeComponent();
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void button1_Click(object sender, EventArgs e)
        {
            string aramaTerimi = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(aramaTerimi))
            {
                MessageBox.Show("Lütfen bir arama terimi girin.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "";

                // RadioButton seçimine göre sorgu değişiyor
                if (radioButton1.Checked)
                {
                    query = "SELECT kitap_ad, kitap_yazar, kitap_turu FROM yazar_kitap WHERE kitap_ad LIKE @arama";
                }
                else if (radioButton2.Checked)
                {
                    query = "SELECT kitap_ad, kitap_yazar, kitap_turu FROM yazar_kitap WHERE kitap_yazar LIKE @arama";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@arama", "%" + aramaTerimi + "%");

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                listView1.Items.Clear(); // ListView temizle

                while (dr.Read())
                {
                    ListViewItem item = new ListViewItem(dr["kitap_ad"].ToString());
                    item.SubItems.Add(dr["kitap_yazar"].ToString());
                    item.SubItems.Add(dr["kitap_turu"].ToString());
                    listView1.Items.Add(item);
                }

                if (listView1.Items.Count == 0)
                {
                    MessageBox.Show("Aradığınız kriterlere uygun kitap bulunamadı.");
                }
            }
        }

        private void FormKitapAra_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.Columns.Add("Kitap Adı", 150);
            listView1.Columns.Add("Yazar", 150);
            listView1.Columns.Add("Tür", 100);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT kitap_ad, kitap_yazar, kitap_turu FROM yazar_kitap";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                listView1.Items.Clear(); // ListView temizle

                while (dr.Read())
                {
                    ListViewItem item = new ListViewItem(dr["kitap_ad"].ToString());
                    item.SubItems.Add(dr["kitap_yazar"].ToString());
                    item.SubItems.Add(dr["kitap_turu"].ToString());
                    listView1.Items.Add(item);
                }

                if (listView1.Items.Count == 0)
                {
                    MessageBox.Show("Veritabanında hiç kitap bulunamadı.");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();      // Arama kutusunu temizle
            listView1.Items.Clear();
        }
    }
}
