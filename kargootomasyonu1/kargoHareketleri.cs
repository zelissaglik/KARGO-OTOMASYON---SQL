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
    public partial class kargoHareketleri : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        int HareketID = 0;
        public kargoHareketleri()
        {
            InitializeComponent();
        }

        private void kargoHareketleri_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft inci-pembe / gül kuvars)
            this.BackColor = Color.FromArgb(250, 245, 248);

            // 2. Etiketler, TextBox'lar, ComboBox'lar ve DateTimePicker
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(118, 72, 96); // Koyu gül-mürdüm
                    lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.FromArgb(80, 48, 65);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.FromArgb(80, 48, 65);
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(254, 251, 253);
                    dtp.CalendarTitleBackColor = Color.FromArgb(142, 96, 118);
                    dtp.CalendarTitleForeColor = Color.White;
                    dtp.CalendarForeColor = Color.FromArgb(80, 48, 65);
                }
            }

            // 3. Butonlar (buton isimlerin farklıysa düzenleyebilirsin)
            Button[] butonlar = { btnEkle, btnGuncelle, btnSil, btnListele };
            Color[] renkler = {
    Color.FromArgb(206, 128, 152), // Ekle - Gül Kuvars
    Color.FromArgb(182, 124, 158), // Güncelle - Soft Mauve
    Color.FromArgb(196, 98, 112),  // Sil - Koyu Gül Kurusu
    Color.FromArgb(142, 96, 118)   // Listele - Dumanlı Mürdüm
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
            dgvKargoHareketleri.BackgroundColor = Color.FromArgb(254, 251, 253);
            dgvKargoHareketleri.BorderStyle = BorderStyle.None;
            dgvKargoHareketleri.EnableHeadersVisualStyles = false;
            dgvKargoHareketleri.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(142, 96, 118);
            dgvKargoHareketleri.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKargoHareketleri.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvKargoHareketleri.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 234, 240);
            dgvKargoHareketleri.DefaultCellStyle.SelectionBackColor = Color.FromArgb(228, 194, 210);
            dgvKargoHareketleri.DefaultCellStyle.SelectionForeColor = Color.FromArgb(65, 35, 50);
            dgvKargoHareketleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ComboBoxlariDoldur();
            Listele();

            // DataGridView temiz görünüm ayarları
            dgvKargoHareketleri.ReadOnly = true;
            dgvKargoHareketleri.AllowUserToAddRows = false;
            dgvKargoHareketleri.AllowUserToDeleteRows = false;
            dgvKargoHareketleri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKargoHareketleri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ComboBoxlariDoldur()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                // Kargolar (Kullanıcı TakipNo görsün, arkada KargoID tutsun)
                SqlDataAdapter daKargo = new SqlDataAdapter("SELECT KargoID, TakipNo FROM Kargolar", baglanti);
                DataTable dtKargo = new DataTable();
                daKargo.Fill(dtKargo);
                cmbKargo.DisplayMember = "TakipNo";
                cmbKargo.ValueMember = "KargoID";
                cmbKargo.DataSource = dtKargo;

                // Şubeler
                SqlDataAdapter daSube = new SqlDataAdapter("SELECT SubeID, SubeAdi FROM Subeler", baglanti);
                DataTable dtSube = new DataTable();
                daSube.Fill(dtSube);
                cmbSube.DisplayMember = "SubeAdi";
                cmbSube.ValueMember = "SubeID";
                cmbSube.DataSource = dtSube;

                // Kargo Durumları
                SqlDataAdapter daDurum = new SqlDataAdapter("SELECT DurumID, DurumAdi FROM KargoDurumlari", baglanti);
                DataTable dtDurum = new DataTable();
                daDurum.Fill(dtDurum);
                cmbDurum.DisplayMember = "DurumAdi";
                cmbDurum.ValueMember = "DurumID";
                cmbDurum.DataSource = dtDurum;
            }
        }

        private void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "SELECT * FROM KargoHareketleri";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKargoHareketleri.DataSource = dt;
            }
        }

        private void Temizle()
        {
            HareketID = 0;
            dtpIslemTarihi.Value = DateTime.Now;
            txtAciklama.Clear();
        

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = @"INSERT INTO KargoHareketleri 
                                (KargoID, SubeID, DurumID, IslemTarihi, Aciklama) 
                                VALUES (@kargo, @sube, @durum, @tarih, @aciklama)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@kargo", cmbKargo.SelectedValue);
                cmd.Parameters.AddWithValue("@sube", cmbSube.SelectedValue);
                cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedValue);
                cmd.Parameters.AddWithValue("@tarih", dtpIslemTarihi.Value);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo hareketi eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (HareketID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz hareketi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = @"UPDATE KargoHareketleri SET 
                                KargoID=@kargo, SubeID=@sube, DurumID=@durum, 
                                IslemTarihi=@tarih, Aciklama=@aciklama 
                                WHERE HareketID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@kargo", cmbKargo.SelectedValue);
                cmd.Parameters.AddWithValue("@sube", cmbSube.SelectedValue);
                cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedValue);
                cmd.Parameters.AddWithValue("@tarih", dtpIslemTarihi.Value);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text.Trim());
                cmd.Parameters.AddWithValue("@id", HareketID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo hareketi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (HareketID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz hareketi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "DELETE FROM KargoHareketleri WHERE HareketID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@id", HareketID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo hareketi silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void dgvKargoHareketleri_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKargoHareketleri.Rows[e.RowIndex];
                HareketID = Convert.ToInt32(row.Cells["HareketID"].Value);
                cmbKargo.SelectedValue = row.Cells["KargoID"].Value;
                cmbSube.SelectedValue = row.Cells["SubeID"].Value;
                cmbDurum.SelectedValue = row.Cells["DurumID"].Value;

                if (row.Cells["IslemTarihi"].Value != DBNull.Value)
                    dtpIslemTarihi.Value = Convert.ToDateTime(row.Cells["IslemTarihi"].Value);

                txtAciklama.Text = row.Cells["Aciklama"].Value?.ToString() ?? "";
            }
        }
    }
}
