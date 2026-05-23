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
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;



namespace Kitap_Uygulaması
{
    public partial class kitap_bölüm_yaz : Form
    {
        private int recordId;
      /*  public kitap_bölüm_yaz(int id)
        {
            recordId = id;
            InitializeComponent();
        }*/

       // private int recordId;
        private string bolumAdi;
        private int sayfaSayisi;

        // Mevcut constructor
        public kitap_bölüm_yaz(int id)
        {
            recordId = id;
            InitializeComponent();
            comboBox1.SelectionChangeCommitted += comboBox1_SelectionChangeCommitted;
        }

        // Yeni constructor (3 parametreli)
        public kitap_bölüm_yaz(int id, string bolumAdi, int sayfaSayisi)
        {
            recordId = id;
            this.bolumAdi = bolumAdi;
            this.sayfaSayisi = sayfaSayisi;
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int selectionStart = richTextBox1.SelectionStart;
            int selectionLength = richTextBox1.SelectionLength;
            richTextBox1.Select(selectionStart, selectionLength);
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog.Color; // Seçilen rengi uygulayalım
            }
            
            colorDialog1.FullOpen = true;
            colorDialog1.ShowHelp = true;
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {

                richTextBox1.BackColor = colorDialog1.Color;
            }
        }
        string baglantidizesi = "Data Source=localhost;Initial Catalog=kitap_uygulaması;User ID=sa;Password=xsa159;TrustServerCertificate=True";
        private void button2_Click(object sender, EventArgs e)
        {
            int selectionStart = richTextBox1.SelectionStart;
            int selectionLength = richTextBox1.SelectionLength;
            FontDialog fontDialog = new FontDialog();
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog.Font; // Seçilen fontu uygulayalım
            }

            // Önceki seçimi geri yükleyelim
            richTextBox1.Select(selectionStart, selectionLength);
            
            fontDialog1.ShowColor = true;
            fontDialog1.MaxSize = 25;
            fontDialog1.MinSize = 15;
            fontDialog1.ShowApply = true;
            fontDialog1.ShowHelp = true;
            DialogResult sonuc = fontDialog1.ShowDialog();
            if (sonuc == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog1.Font;
                richTextBox1.ForeColor = fontDialog1.Color;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(baglantidizesi))
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(
                    "INSERT INTO kitap_bolum (KitapID, BolumAdi, BolumMetni) VALUES (@KitapID, @BolumAdi, @BolumMetni)", baglanti);

                komut.Parameters.AddWithValue("@KitapID", recordId); // kitap_yaz’dan gelen ID
                komut.Parameters.AddWithValue("@BolumAdi", textBox1.Text);
                komut.Parameters.AddWithValue("@BolumMetni", richTextBox1.Rtf);

                int satir = komut.ExecuteNonQuery();
                if (satir > 0)
                {
                    MessageBox.Show("Bölüm başarıyla eklendi!");
                }
                else
                {
                    MessageBox.Show("Bölüm eklenemedi.");
                }
            }



            SaveFileDialog kayıt = new SaveFileDialog();
            kayıt.Filter = "PDF Dosyaları (*.pdf)|*.pdf";
            kayıt.Title = "Kitap";

            if (kayıt.ShowDialog() == DialogResult.OK)
            {
                string pdffilepath = kayıt.FileName;
                using (FileStream dosya = File.Open(pdffilepath, FileMode.Create))
                {
                    using (PdfWriter pdfWriter = new PdfWriter(dosya))
                    {
                        using (PdfDocument pdfDocument = new PdfDocument(pdfWriter))
                        {
                            Document döküment = new Document(pdfDocument);
                            string rich = richTextBox1.Text;
                            Paragraph paragraf = new Paragraph(rich);
                            döküment.Add(paragraf);
                            döküment.Close();                       }
                    }

                    MessageBox.Show("Bölüm başarıyla kaydedildi!");
                }
            }


           /* if (satır > 0)
            {
                MessageBox.Show("Bölümünüz Kaydedildi");
            }
            else { MessageBox.Show("kaydedilmedi"); }



            */


        }




        private void kitap_bölüm_yaz_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT BolumID, BolumAdi FROM kitap_bolum WHERE KitapID=@id";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@id", recordId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "BolumAdi";
                comboBox1.ValueMember = "BolumID";
            }
        }


        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {

            if (Convert.ToInt32(comboBox1.SelectedValue) == 0)
            {
                // Kullanıcı "Bölüm Seç" satırında, hiçbir şey doldurma
                textBox1.Clear();
                richTextBox1.Clear();
                return;
            }

            // Gerçek bölüm seçildiyse verileri getir
            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "SELECT BolumAdi, BolumMetni FROM kitap_bolum WHERE BolumID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", comboBox1.SelectedValue);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    textBox1.Text = dr["BolumAdi"].ToString();
                    richTextBox1.Text = dr["BolumMetni"].ToString();
                }
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int bolumID = Convert.ToInt32(comboBox1.SelectedValue);

            using (SqlConnection conn = new SqlConnection(baglantidizesi))
            {
                string query = "UPDATE kitap_bolum SET BolumAdi=@adi, BolumMetni=@metin WHERE BolumID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@adi", textBox1.Text);
                cmd.Parameters.AddWithValue("@metin", richTextBox1.Text);
                cmd.Parameters.AddWithValue("@id", bolumID);

                conn.Open();
                int satir = cmd.ExecuteNonQuery();
                if (satir > 0)
                    MessageBox.Show("Bölüm güncellendi!");
                else
                    MessageBox.Show("Güncelleme başarısız.");
            }
        }
    }
}
