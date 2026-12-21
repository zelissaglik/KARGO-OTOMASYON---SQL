using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
namespace kargootomasyonu1
{
    public partial class kuryeler : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        int KuryeID = 0;
        public kuryeler()
        {
            InitializeComponent();
        }

        private void dgvKuryeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Seçili satırdaki Plaka bilgisini TextBox'a yazar
            txtPlaka.Text = dgvKuryeler.CurrentRow.Cells["Plaka"].Value.ToString();

            // Seçili satırdaki AktifMi bilgisini (1/0 veya True/False) CheckBox tikine çevirir
            if (dgvKuryeler.CurrentRow.Cells["AktifMi"].Value != DBNull.Value)
            {
                chkAktif.Checked = Convert.ToBoolean(dgvKuryeler.CurrentRow.Cells["AktifMi"].Value);
            }
            else
            {
                chkAktif.Checked = false; // Veritabanında boş (NULL) gelirse hata vermemesi için
            }
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKuryeler.Rows[e.RowIndex];
                KuryeID = Convert.ToInt32(row.Cells["KuryeID"].Value);
                txtAdSoyad.Text = row.Cells["AdSoyad"].Value.ToString();
                mskTelefon.Text = row.Cells["Telefon"].Value.ToString();
                cmbSube.SelectedValue = row.Cells["SubeID"].Value;
            }
        }

        private void kuryeler_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft pudra-lila)
            this.BackColor = Color.FromArgb(249, 244, 252);

            // 2. Etiketler, TextBox'lar ve Şube ComboBox'ı
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(102, 58, 108); // Koyu lavanta
                    lbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.FromArgb(80, 45, 90);
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.BackColor = Color.White;
                    cmb.ForeColor = Color.FromArgb(80, 45, 90);
                    cmb.FlatStyle = FlatStyle.Flat;
                }
            }

            // 3. Butonlar
            Button[] butonlar = { btnEkle, btnGuncelle, btnSil, btnListele };
            Color[] renkler = {
    Color.FromArgb(186, 120, 194), // Ekle - Tatlı Leylak
    Color.FromArgb(219, 134, 178), // Güncelle - Pembe Orkide
    Color.FromArgb(204, 102, 136), // Sil - Koyu Gül Kurusu
    Color.FromArgb(138, 98, 158)   // Listele - Mürdüm Lila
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
            dgvKuryeler.BackgroundColor = Color.FromArgb(252, 249, 255);
            dgvKuryeler.BorderStyle = BorderStyle.None;
            dgvKuryeler.EnableHeadersVisualStyles = false;
            dgvKuryeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(138, 98, 158);
            dgvKuryeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKuryeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvKuryeler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 232, 248);
            dgvKuryeler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 190, 235);
            dgvKuryeler.DefaultCellStyle.SelectionForeColor = Color.FromArgb(65, 30, 75);
            dgvKuryeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SubeleriYukle();
            Listele();
        }
        private void SubeleriYukle()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "SELECT SubeID, SubeAdi FROM Subeler";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbSube.DisplayMember = "SubeAdi";
                cmbSube.ValueMember = "SubeID";
                cmbSube.DataSource = dt;
            }
        }

        private void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "SELECT * FROM Kuryeler";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKuryeler.DataSource = dt;
            }
        }

        private void Temizle()
        {
            KuryeID = 0;
            txtAdSoyad.Clear();
            mskTelefon.Clear();
            if (cmbSube.Items.Count > 0)
                cmbSube.SelectedIndex = 0;
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            
            

            
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "INSERT INTO Kuryeler (AdSoyad, Telefon, SubeID) VALUES (@ad, @tel, @subeId)";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@ad", txtAdSoyad.Text.Trim());
                cmd.Parameters.AddWithValue("@tel", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@subeId", cmbSube.SelectedValue);
                cmd.Parameters.AddWithValue("@Ad", txtAdSoyad.Text);
                cmd.Parameters.AddWithValue("@Telefon", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@SubeID", cmbSube.SelectedValue);
                cmd.Parameters.AddWithValue("@Plaka", txtPlaka.Text);
                cmd.Parameters.AddWithValue("@AktifMi", chkAktif.Checked);
                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kurye eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (KuryeID == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellemek istediğiniz kuryeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "UPDATE Kuryeler SET AdSoyad=@ad, Telefon=@tel, SubeID=@subeId WHERE KuryeID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@Ad", txtAdSoyad.Text.Trim());
                cmd.Parameters.AddWithValue("@Telefon", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@SubeID", cmbSube.SelectedValue);
                cmd.Parameters.AddWithValue("@KuryeID", KuryeID);
                cmd.Parameters.AddWithValue("@Ad", txtAdSoyad.Text);
                cmd.Parameters.AddWithValue("@Telefon", mskTelefon.Text);
                cmd.Parameters.AddWithValue("@SubeID", cmbSube.SelectedValue);
                cmd.Parameters.AddWithValue("@Plaka", txtPlaka.Text);
                cmd.Parameters.AddWithValue("@AktifMi", chkAktif.Checked);
                cmd.Parameters.AddWithValue("@KuryeID", KuryeID); 
                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kurye bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (KuryeID == 0)
            {
                MessageBox.Show("Lütfen tablodan silmek istediğiniz kuryeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string sorgu = "DELETE FROM Kuryeler WHERE KuryeID=@id";
                SqlCommand cmd = new SqlCommand(sorgu, baglanti);
                cmd.Parameters.AddWithValue("@id", KuryeID);

                baglanti.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Kurye silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Listele();
            Temizle();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}
