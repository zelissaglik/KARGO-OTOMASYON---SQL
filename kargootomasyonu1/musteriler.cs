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
    public partial class musteriler : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        int MusteriID = 0;
        public musteriler()
        {
            InitializeComponent();
        }

        private void musteriler_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft pudra pembesi)
            this.BackColor = Color.FromArgb(255, 245, 248);

            // 2. Etiketlerin (Label) rengi ve fontu
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(122, 59, 86); // Koyu gül kurusu
                    lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.FromArgb(90, 45, 65);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
            }

            // 3. Butonlar (buton isimlerin farklıysa düzenleyebilirsin)
            Button[] butonlar = { btnEkle, btnGuncelle, btnSil, btnListele };
            Color[] renkler = {
    Color.FromArgb(232, 114, 154), // Ekle - Gül Pembesi
    Color.FromArgb(217, 130, 181), // Güncelle - Soft Orkide
    Color.FromArgb(214, 93, 115),  // Sil - Şeftali Gül
    Color.FromArgb(173, 102, 138)  // Listele - Mürdüm Pembesi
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
            dgvMusteriler.BackgroundColor = Color.FromArgb(255, 250, 252);
            dgvMusteriler.BorderStyle = BorderStyle.None;
            dgvMusteriler.EnableHeadersVisualStyles = false;
            dgvMusteriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(173, 102, 138);
            dgvMusteriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMusteriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvMusteriler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 232, 239);
            dgvMusteriler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(244, 178, 200);
            dgvMusteriler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(70, 30, 50);
            dgvMusteriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Listele();
        }
        void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Musteriler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMusteriler.DataSource = dt;
            }
        }

        void Temizle()
        {
            MusteriID = 0;
            txtAdSoyad.Clear();
            mskTelefon.Clear();
            txtEmail.Clear();
            txtSehir.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen müşteri ad soyad bilgisini girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "INSERT INTO Musteriler (AdSoyad, Telefon, Email, Sehir, Adres) VALUES (@AdSoyad, @Telefon, @Email, @Sehir, @Adres)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@AdSoyad", txtAdSoyad.Text.Trim());
                cmd.Parameters.AddWithValue("@Telefon", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Sehir", txtSehir.Text.Trim());
                cmd.Parameters.AddWithValue("@Adres", txtAdres.Text.Trim());

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (MusteriID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "UPDATE Musteriler SET AdSoyad=@ad, Telefon=@tel, Email=@email, Sehir=@sehir, Adres=@adres WHERE MusteriID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                cmd.Parameters.AddWithValue("@tel", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@sehir", txtSehir.Text.Trim());
                cmd.Parameters.AddWithValue("@adres", txtAdres.Text.Trim());
                cmd.Parameters.AddWithValue("@id", MusteriID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (MusteriID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection baglanti = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand("DELETE FROM Musteriler WHERE MusteriID=@id", baglanti);
                        cmd.Parameters.AddWithValue("@id", MusteriID);
                        baglanti.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Müşteri silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Listele();
                    Temizle();
                }
                catch (SqlException)
                {
                    MessageBox.Show("Bu müşteriye ait kargo kayıtları olduğu için silinemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    


        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void dgvMusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMusteriler.Rows[e.RowIndex];
                MusteriID = Convert.ToInt32(row.Cells["MusteriID"].Value);
                txtAdSoyad.Text = row.Cells["AdSoyad"].Value.ToString();
                mskTelefon.Text = row.Cells["Telefon"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtSehir.Text = row.Cells["Sehir"].Value.ToString();
                txtAdres.Text = row.Cells["Adres"].Value.ToString();
            }
        
        }
    }
}
