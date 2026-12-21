using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kargootomasyonu1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btn_KargoDurumlari_Click(object sender, EventArgs e)
        {
            KargoDurumlari1 frm = new KargoDurumlari1();
            frm.ShowDialog();
        }

        private void btn_subeler_Click(object sender, EventArgs e)
        {
            subeler frm = new subeler();
            frm.ShowDialog();
        }

        private void btn_Musteriler_Click(object sender, EventArgs e)
        {
            musteriler frm = new musteriler();
            frm.ShowDialog();
        }

        private void btn_Kuryeler_Click(object sender, EventArgs e)
        {
            kuryeler frm = new kuryeler();
            frm.ShowDialog();
        }

        private void btn_Kargolar_Click(object sender, EventArgs e)
        {
            kargolar frm = new kargolar();
            frm.ShowDialog();
        }

        private void btn_KargoHareketleri_Click(object sender, EventArgs e)
        {
            kargoHareketleri frm = new kargoHareketleri();
            frm.ShowDialog();
        }

        private void btn_Loglar_Click(object sender, EventArgs e)
        {
            islemLoglari frm = new islemLoglari();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 girisEkrani = new Form1();
            girisEkrani.Show();
            this.Close(); 
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    string yazi = btn.Text.ToUpper().Trim();

                    if (yazi.Contains("ŞUBELER"))
                        IkonAyarla(btn, "icons8-office-building-100.png");
                    else if (yazi.Contains("MÜŞTERİLER"))
                        IkonAyarla(btn, "icons8-customers-100.png");
                    else if (yazi.Contains("KURYELER"))
                        IkonAyarla(btn, "icons8-courier-100.png");
                    else if (yazi.Contains("KARGO DURUMLARI"))
                        IkonAyarla(btn, "icons8-checkmark-100.png");
                    else if (yazi.Contains("KARGOLAR"))
                        IkonAyarla(btn, "icons8-cardboard-box-50.png");
                    else if (yazi.Contains("KARGO HAREKETLERİ"))
                        IkonAyarla(btn, "icons8-delivery-time-64.png");
                    else if (yazi.Contains("İŞLEM LOGLARI"))
                        IkonAyarla(btn, "icons8-check-document-100.png");
                    else if (yazi.Contains("GERİ DÖN"))
                        GeriDonIkonAyarla(btn, "icons8-back-arrow-100.png");
                }
            }
        }

        private void IkonAyarla(Button btn, string dosyaAdi)
        {
            string yol = Path.Combine(Application.StartupPath, "ikonlar", dosyaAdi);
            if (!File.Exists(yol)) return;

            Size yaziBoyutu = TextRenderer.MeasureText(
                btn.Text,
                btn.Font,
                new Size(btn.Width - 10, 0),
                TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter
            );

            int bosYukseklik = btn.Height - yaziBoyutu.Height - 24;
            int idealBoyut = Math.Max(20, Math.Min(48, Math.Min(bosYukseklik, btn.Width / 2)));

            btn.Image = new Bitmap(Image.FromFile(yol), new Size(idealBoyut, idealBoyut));
            btn.TextImageRelation = TextImageRelation.ImageAboveText;
            btn.ImageAlign = ContentAlignment.TopCenter;
            btn.TextAlign = ContentAlignment.BottomCenter;
            btn.Padding = new Padding(4, 8, 4, 8);
        }

        private void GeriDonIkonAyarla(Button btn, string dosyaAdi)
        {
            string yol = Path.Combine(Application.StartupPath, "ikonlar", dosyaAdi);
            if (!File.Exists(yol)) return;

            int idealBoyut = Math.Max(14, Math.Min(24, btn.Height - 12));

            btn.Image = new Bitmap(Image.FromFile(yol), new Size(idealBoyut, idealBoyut));
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(6, 0, 4, 0);
        }
    }
    }

