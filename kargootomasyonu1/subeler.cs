using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kargootomasyonu1
{
    public partial class subeler : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        int seciliSubeID = 0;
        public subeler()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dvgSubeler.Rows[e.RowIndex];
                seciliSubeID = Convert.ToInt32(row.Cells["SubeID"].Value);
                txtSubeAdi.Text = row.Cells["SubeAdi"].Value.ToString();
                txtSehir.Text = row.Cells["Sehir"].Value.ToString();
                txtIlce.Text = row.Cells["Ilce"].Value.ToString();
                mskTelefon.Text = row.Cells["Telefon"].Value.ToString();
                txtAdres.Text = row.Cells["Adres"].Value.ToString();
            }
        }

        private void subeler_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft sakura-krem)
            this.BackColor = Color.FromArgb(254, 246, 250);

            // 2. Etiketler ve TextBox'lar
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(134, 62, 88); // Koyu ahududu-gül
                    lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.FromArgb(88, 42, 60);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
            }

            // 3. Butonlar (buton isimlerin farklıysa düzenleyebilirsin)
            Button[] butonlar = { btnEkle, btnGuncelle, btnSil, btnListele };
            Color[] renkler = {
    Color.FromArgb(240, 128, 162), // Ekle - Sakura Pembesi
    Color.FromArgb(216, 134, 174), // Güncelle - Şeker Orkide
    Color.FromArgb(212, 88, 114),  // Sil - Koyu Gül Mercan
    Color.FromArgb(162, 92, 126)   // Listele - Koyu Gül Mürdüm
};

            for (int i = 0; i < butonlar.Length; i++)
            {
                butonlar[i].BackColor = renkler[i];
                butonlar[i].ForeColor = Color.White;
                butonlar[i].FlatStyle = FlatStyle.Flat;
                butonlar[i].FlatAppearance.BorderSize = 0;
                butonlar[i].Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                butonlar[i].Cursor = Cursors.Hand;
            }

            // 4. DataGridView tasarımı
            dvgSubeler.BackgroundColor = Color.FromArgb(255, 251, 253);
            dvgSubeler.BorderStyle = BorderStyle.None;
            dvgSubeler.EnableHeadersVisualStyles = false;
            dvgSubeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(162, 92, 126);
            dvgSubeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dvgSubeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dvgSubeler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 234, 242);
            dvgSubeler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 190, 212);
            dvgSubeler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(72, 30, 48);
            dvgSubeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Listele();
        }
        void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Subeler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dvgSubeler.DataSource = dt;
            }
        }
        void Temizle()
        { {
            seciliSubeID = 0;
            txtSubeAdi.Clear();
            txtSehir.Clear();
            txtIlce.Clear();
            mskTelefon.Clear();
            txtAdres.Clear();
            txtSubeAdi.Focus();
        }
    } 

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubeAdi.Text))
            {
                MessageBox.Show("Lütfen şube adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "INSERT INTO Subeler (SubeAdi, Sehir, Ilce, Telefon, Adres) VALUES (@ad, @sehir, @ilce, @tel, @adres)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", txtSubeAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@sehir", txtSehir.Text.Trim());
                cmd.Parameters.AddWithValue("@ilce", txtIlce.Text.Trim());
                cmd.Parameters.AddWithValue("@tel", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Şube başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (seciliSubeID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz şubeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "UPDATE Subeler SET SubeAdi=@ad, Sehir=@sehir, Ilce=@ilce, Telefon=@tel, Adres=@adres WHERE SubeID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", txtSubeAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@sehir", txtSehir.Text.Trim());
                cmd.Parameters.AddWithValue("@ilce", txtIlce.Text.Trim());
                cmd.Parameters.AddWithValue("@tel", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                cmd.Parameters.AddWithValue("@id", seciliSubeID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Şube bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
              
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (seciliSubeID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz şubeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili şubeyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection baglanti = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Subeler WHERE SubeID=@id", baglanti);
                        cmd.Parameters.AddWithValue("@id", seciliSubeID);
                        baglanti.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Şube silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();

                }
                catch (SqlException)
                {
                    MessageBox.Show("Bu şubeye bağlı kargo veya kurye kayıtları olduğu için silinemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubeAdi.Text))
            {
                MessageBox.Show("Lütfen şube adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "INSERT INTO Subeler (SubeAdi, Sehir, Ilce, Telefon, Adres) VALUES (@ad, @sehir, @ilce, @tel, @adres)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", txtSubeAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@sehir", txtSehir.Text.Trim());
                cmd.Parameters.AddWithValue("@ilce", txtIlce.Text.Trim());
                cmd.Parameters.AddWithValue("@tel", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Şube başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
        
        }
    }
}
