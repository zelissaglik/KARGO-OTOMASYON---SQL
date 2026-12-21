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
    public partial class islemLoglari : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        
        public islemLoglari()
        {
            InitializeComponent();
        }

        private void islemLoglari_Load(object sender, EventArgs e)
        {
            // 1. Form arka planı (Çok soft buzlu mint yeşili)
            this.BackColor = Color.FromArgb(242, 250, 246);

            // 2. LİSTELE butonu tasarımı (buton adın farklıysa düzenleyebilirsin)
            btnListele.BackColor = Color.FromArgb(108, 178, 152); // Soft mint yeşili
            btnListele.ForeColor = Color.White;
            btnListele.FlatStyle = FlatStyle.Flat;
            btnListele.FlatAppearance.BorderSize = 0;
            btnListele.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnListele.Cursor = Cursors.Hand;

            // 3. DataGridView tasarımı
            dgvLoglar.BackgroundColor = Color.FromArgb(248, 253, 250);
            dgvLoglar.BorderStyle = BorderStyle.None;
            dgvLoglar.EnableHeadersVisualStyles = false;
            dgvLoglar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(86, 146, 126); // Koyu mint
            dgvLoglar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoglar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvLoglar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(228, 244, 236);
            dgvLoglar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(182, 224, 204);
            dgvLoglar.DefaultCellStyle.SelectionForeColor = Color.FromArgb(32, 68, 56);
            dgvLoglar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Listele();

            // DataGridView temiz görünüm ayarları
            dgvLoglar.ReadOnly = true;
            dgvLoglar.AllowUserToAddRows = false;
            dgvLoglar.AllowUserToDeleteRows = false;
            dgvLoglar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoglar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Listele()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                // En son yapılan işlem en üstte görünsün diye ORDER BY ekledim.
                // Tablonda ID sütununun adı LogID değilse (örneğin ID veya IslemID ise) burayı güncelle.
                string sorgu = "SELECT * FROM Sistem_Log ORDER BY 1 DESC";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLoglar.DataSource = dt;
            }
        }

       

        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}
