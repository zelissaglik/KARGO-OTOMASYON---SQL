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
    public partial class kargolar : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        int KargoID = 0;
        public kargolar()
        {
            InitializeComponent();
        }

        private void kargolar_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft toz gül-pudra)
            this.BackColor = Color.FromArgb(253, 245, 249);

            // 2. Etiketler, TextBox'lar, ComboBox'lar ve DateTimePicker'lar
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(128, 64, 92); // Koyu toz gül
                    lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.FromArgb(85, 40, 60);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.FromArgb(85, 40, 60);
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(255, 250, 252);
                    dtp.CalendarTitleBackColor = Color.FromArgb(148, 86, 122);
                    dtp.CalendarTitleForeColor = Color.White;
                    dtp.CalendarForeColor = Color.FromArgb(85, 40, 60);
                }
            }

            // 3. Butonlar (buton isimlerin farklıysa düzenleyebilirsin)
            Button[] butonlar = { btnEkle, btnGuncelle, btnSil, btnListele };
            Color[] renkler = {
    Color.FromArgb(214, 108, 148), // Ekle - Canlı Toz Gül
    Color.FromArgb(196, 126, 168), // Güncelle - Soft Orkide-Gül
    Color.FromArgb(198, 86, 108),  // Sil - Koyu Ahududu-Gül
    Color.FromArgb(148, 86, 122)   // Listele - Böğürtlen-Mürdüm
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
            dgvKargolar.BackgroundColor = Color.FromArgb(255, 250, 252);
            dgvKargolar.BorderStyle = BorderStyle.None;
            dgvKargolar.EnableHeadersVisualStyles = false;
            dgvKargolar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(148, 86, 122);
            dgvKargolar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKargolar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvKargolar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 232, 240);
            dgvKargolar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 186, 208);
            dgvKargolar.DefaultCellStyle.SelectionForeColor = Color.FromArgb(70, 30, 50);
            dgvKargolar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ComboBoxlariDoldur();
            Listele();
        }
        private void ComboBoxlariDoldur()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                // Gönderici
                SqlDataAdapter daGonderici = new SqlDataAdapter("SELECT MusteriID, AdSoyad FROM Musteriler", baglanti);
                DataTable dtGonderici = new DataTable();
                daGonderici.Fill(dtGonderici);
                cmbGonderici.DisplayMember = "AdSoyad";
                cmbGonderici.ValueMember = "MusteriID";
                cmbGonderici.DataSource = dtGonderici;

                // Alıcı
                SqlDataAdapter daAlici = new SqlDataAdapter("SELECT MusteriID, AdSoyad FROM Musteriler", baglanti);
                DataTable dtAlici = new DataTable();
                daAlici.Fill(dtAlici);
                cmbAlici.DisplayMember = "AdSoyad";
                cmbAlici.ValueMember = "MusteriID";
                cmbAlici.DataSource = dtAlici;

                // Çıkış Şube
                SqlDataAdapter daCikis = new SqlDataAdapter("SELECT SubeID, SubeAdi FROM Subeler", baglanti);
                DataTable dtCikis = new DataTable();
                daCikis.Fill(dtCikis);
                cmbCikisSube.DisplayMember = "SubeAdi";
                cmbCikisSube.ValueMember = "SubeID";
                cmbCikisSube.DataSource = dtCikis;

                // Varış Şube
                SqlDataAdapter daVaris = new SqlDataAdapter("SELECT SubeID, SubeAdi FROM Subeler", baglanti);
                DataTable dtVaris = new DataTable();
                daVaris.Fill(dtVaris);
                cmbVarisSube.DisplayMember = "SubeAdi";
                cmbVarisSube.ValueMember = "SubeID";
                cmbVarisSube.DataSource = dtVaris;

                // Kuryeler
                SqlDataAdapter daKurye = new SqlDataAdapter("SELECT KuryeID, AdSoyad FROM Kuryeler", baglanti);
                DataTable dtKurye = new DataTable();
                daKurye.Fill(dtKurye);
                cmbKurye.DisplayMember = "AdSoyad";
                cmbKurye.ValueMember = "KuryeID";
                cmbKurye.DataSource = dtKurye;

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
                string sorgu = "SELECT * FROM Kargolar";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKargolar.DataSource = dt;
            }
        }

        private void Temizle()
        {
            KargoID = 0;
            txtTakipNo.Clear();
            txtAgirlikKg.Clear();
            txtUcret.Clear();
            dtpGonderimTarihi.Value = DateTime.Now;
            dtpTahminiTeslim.Value = DateTime.Now;
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = @"INSERT INTO Kargolar 
                                (TakipNo, GondericiID, AliciID, CikisSubeID, VarisSubeID, KuryeID, DurumID, AgirlikKg, Ucret, GonderimTarihi, TahminiTeslimTarihi) 
                                VALUES (@takip, @gonderici, @alici, @cikis, @varis, @kurye, @durum, @agirlik, @ucret, @gonderim, @tahmini)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@takip", txtTakipNo.Text.Trim());
                cmd.Parameters.AddWithValue("@gonderici", cmbGonderici.SelectedValue);
                cmd.Parameters.AddWithValue("@alici", cmbAlici.SelectedValue);
                cmd.Parameters.AddWithValue("@cikis", cmbCikisSube.SelectedValue);
                cmd.Parameters.AddWithValue("@varis", cmbVarisSube.SelectedValue);
                cmd.Parameters.AddWithValue("@kurye", cmbKurye.SelectedValue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedValue);
                cmd.Parameters.AddWithValue("@agirlik", Convert.ToDecimal(txtAgirlikKg.Text));
                cmd.Parameters.AddWithValue("@ucret", Convert.ToDecimal(txtUcret.Text));
                cmd.Parameters.AddWithValue("@gonderim", dtpGonderimTarihi.Value);
                cmd.Parameters.AddWithValue("@tahmini", dtpTahminiTeslim.Value.Date);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (KargoID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz kargoyu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = @"UPDATE Kargolar SET 
                                TakipNo=@takip, GondericiID=@gonderici, AliciID=@alici, 
                                CikisSubeID=@cikis, VarisSubeID=@varis, KuryeID=@kurye, 
                                DurumID=@durum, AgirlikKg=@agirlik, Ucret=@ucret,
                                GonderimTarihi=@gonderim, TahminiTeslimTarihi=@tahmini
                                WHERE KargoID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@takip", txtTakipNo.Text.Trim());
                cmd.Parameters.AddWithValue("@gonderici", cmbGonderici.SelectedValue);
                cmd.Parameters.AddWithValue("@alici", cmbAlici.SelectedValue);
                cmd.Parameters.AddWithValue("@cikis", cmbCikisSube.SelectedValue);
                cmd.Parameters.AddWithValue("@varis", cmbVarisSube.SelectedValue);
                cmd.Parameters.AddWithValue("@kurye", cmbKurye.SelectedValue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@durum", cmbDurum.SelectedValue);
                cmd.Parameters.AddWithValue("@agirlik", Convert.ToDecimal(txtAgirlikKg.Text));
                cmd.Parameters.AddWithValue("@ucret", Convert.ToDecimal(txtUcret.Text));
                cmd.Parameters.AddWithValue("@gonderim", dtpGonderimTarihi.Value);
                cmd.Parameters.AddWithValue("@tahmini", dtpTahminiTeslim.Value.Date);
                cmd.Parameters.AddWithValue("@id", KargoID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (KargoID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz kargoyu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "DELETE FROM Kargolar WHERE KargoID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@id", KargoID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kargo silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void dgvKargolar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKargolar.Rows[e.RowIndex];
                KargoID = Convert.ToInt32(row.Cells["KargoID"].Value);
                txtTakipNo.Text = row.Cells["TakipNo"].Value.ToString();
                cmbGonderici.SelectedValue = row.Cells["GondericiID"].Value;
                cmbAlici.SelectedValue = row.Cells["AliciID"].Value;
                cmbCikisSube.SelectedValue = row.Cells["CikisSubeID"].Value;
                cmbVarisSube.SelectedValue = row.Cells["VarisSubeID"].Value;

                if (row.Cells["KuryeID"].Value != DBNull.Value)
                    cmbKurye.SelectedValue = row.Cells["KuryeID"].Value;

                cmbDurum.SelectedValue = row.Cells["DurumID"].Value;
                txtAgirlikKg.Text = row.Cells["AgirlikKg"].Value.ToString();
                txtUcret.Text = row.Cells["Ucret"].Value.ToString();

                if (row.Cells["GonderimTarihi"].Value != DBNull.Value)
                    dtpGonderimTarihi.Value = Convert.ToDateTime(row.Cells["GonderimTarihi"].Value);

                if (row.Cells["TahminiTeslimTarihi"].Value != DBNull.Value)
                    dtpTahminiTeslim.Value = Convert.ToDateTime(row.Cells["TahminiTeslimTarihi"].Value);
            }
        }
    }
}
