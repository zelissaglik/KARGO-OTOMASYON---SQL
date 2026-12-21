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
    public partial class KargoDurumlari1 : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        int DurumID = 0;
        public KargoDurumlari1()
        {
            InitializeComponent();
        }

        private void dgvKargoDurumlari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKargoDurumlari.Rows[e.RowIndex];
                DurumID = Convert.ToInt32(row.Cells["DurumID"].Value);
                txtDurumAdi.Text = row.Cells["DurumAdi"].Value.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            }
        }

        private void KargoDurumlari1_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft şeftali-krem)
            this.BackColor = Color.FromArgb(255, 246, 242);

            // 2. Etiketler ve TextBox'lar
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(138, 74, 72); // Koyu gül-tarçın
                    lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.FromArgb(95, 50, 48);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
            }

            // 3. Butonlar (buton isimlerin farklıysa düzenleyebilirsin)
            Button[] butonlar = { btnEkle, btnGuncelle, btnSil, btnListele };
            Color[] renkler = {
    Color.FromArgb(236, 134, 128), // Ekle - Tatlı Somon
    Color.FromArgb(224, 146, 118), // Güncelle - Soft Şeftali
    Color.FromArgb(207, 94, 102),  // Sil - Koyu Gül Kırmızısı
    Color.FromArgb(168, 96, 104)   // Listele - Koyu Gül Kurusu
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
            dgvKargoDurumlari.BackgroundColor = Color.FromArgb(255, 250, 248);
            dgvKargoDurumlari.BorderStyle = BorderStyle.None;
            dgvKargoDurumlari.EnableHeadersVisualStyles = false;
            dgvKargoDurumlari.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(168, 96, 104);
            dgvKargoDurumlari.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKargoDurumlari.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvKargoDurumlari.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 236, 230);
            dgvKargoDurumlari.DefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 198, 188);
            dgvKargoDurumlari.DefaultCellStyle.SelectionForeColor = Color.FromArgb(80, 35, 35);
            dgvKargoDurumlari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Listele();
        }
        private void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "SELECT * FROM KargoDurumlari";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKargoDurumlari.DataSource = dt;
            }
        }

        private void Temizle()
        {
            DurumID = 0;
            txtDurumAdi.Clear();
            txtAciklama.Clear();
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "INSERT INTO KargoDurumlari (DurumAdi, Aciklama) VALUES (@durum, @aciklama)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@durum", txtDurumAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo durumu eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (DurumID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz durumu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "UPDATE KargoDurumlari SET DurumAdi=@durum, Aciklama=@aciklama WHERE DurumID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@durum", txtDurumAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                cmd.Parameters.AddWithValue("@id", DurumID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo durumu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (DurumID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz durumu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "DELETE FROM KargoDurumlari WHERE DurumID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@id", DurumID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo durumu silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}
