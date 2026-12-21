using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Threading;
namespace kargootomasyonu1
{
    public partial class Form1 : Form
    {
        private  static string connectionString;
        public Form1()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["KargoDBConnectionString"].ConnectionString;
        }

        

        private void btn_connection_Click(object sender, EventArgs e)
        {
            
        
            Form2 anaForm = new Form2();
            anaForm.Show();
            this.Hide(); 
        
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    if (connection.State == ConnectionState.Open)
                    {
                        MessageBox.Show("1 saniye sonra yönlendirileceksiniz","Bağlantı AÇIK",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                Thread.Sleep(1000);
                
                this.Hide();
               
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata= " + ex);
            }

        }
    }
}
