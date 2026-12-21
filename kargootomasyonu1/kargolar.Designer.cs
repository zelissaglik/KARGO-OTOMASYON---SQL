namespace kargootomasyonu1
{
    partial class kargolar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtTakipNo = new System.Windows.Forms.TextBox();
            this.txtUcret = new System.Windows.Forms.TextBox();
            this.txtAgirlikKg = new System.Windows.Forms.TextBox();
            this.cmbGonderici = new System.Windows.Forms.ComboBox();
            this.cmbAlici = new System.Windows.Forms.ComboBox();
            this.cmbCikisSube = new System.Windows.Forms.ComboBox();
            this.cmbVarisSube = new System.Windows.Forms.ComboBox();
            this.cmbKurye = new System.Windows.Forms.ComboBox();
            this.dgvKargolar = new System.Windows.Forms.DataGridView();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnListele = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.dtpGonderimTarihi = new System.Windows.Forms.DateTimePicker();
            this.dtpTahminiTeslim = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKargolar)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTakipNo
            // 
            this.txtTakipNo.Location = new System.Drawing.Point(202, 33);
            this.txtTakipNo.Name = "txtTakipNo";
            this.txtTakipNo.Size = new System.Drawing.Size(100, 20);
            this.txtTakipNo.TabIndex = 0;
            // 
            // txtUcret
            // 
            this.txtUcret.Location = new System.Drawing.Point(202, 384);
            this.txtUcret.Name = "txtUcret";
            this.txtUcret.Size = new System.Drawing.Size(100, 20);
            this.txtUcret.TabIndex = 1;
            // 
            // txtAgirlikKg
            // 
            this.txtAgirlikKg.Location = new System.Drawing.Point(202, 357);
            this.txtAgirlikKg.Name = "txtAgirlikKg";
            this.txtAgirlikKg.Size = new System.Drawing.Size(100, 20);
            this.txtAgirlikKg.TabIndex = 2;
            // 
            // cmbGonderici
            // 
            this.cmbGonderici.FormattingEnabled = true;
            this.cmbGonderici.Location = new System.Drawing.Point(181, 81);
            this.cmbGonderici.Name = "cmbGonderici";
            this.cmbGonderici.Size = new System.Drawing.Size(121, 21);
            this.cmbGonderici.TabIndex = 3;
            // 
            // cmbAlici
            // 
            this.cmbAlici.FormattingEnabled = true;
            this.cmbAlici.Location = new System.Drawing.Point(181, 126);
            this.cmbAlici.Name = "cmbAlici";
            this.cmbAlici.Size = new System.Drawing.Size(121, 21);
            this.cmbAlici.TabIndex = 4;
            // 
            // cmbCikisSube
            // 
            this.cmbCikisSube.FormattingEnabled = true;
            this.cmbCikisSube.Location = new System.Drawing.Point(181, 181);
            this.cmbCikisSube.Name = "cmbCikisSube";
            this.cmbCikisSube.Size = new System.Drawing.Size(121, 21);
            this.cmbCikisSube.TabIndex = 5;
            // 
            // cmbVarisSube
            // 
            this.cmbVarisSube.FormattingEnabled = true;
            this.cmbVarisSube.Location = new System.Drawing.Point(181, 230);
            this.cmbVarisSube.Name = "cmbVarisSube";
            this.cmbVarisSube.Size = new System.Drawing.Size(121, 21);
            this.cmbVarisSube.TabIndex = 6;
            // 
            // cmbKurye
            // 
            this.cmbKurye.FormattingEnabled = true;
            this.cmbKurye.Location = new System.Drawing.Point(181, 275);
            this.cmbKurye.Name = "cmbKurye";
            this.cmbKurye.Size = new System.Drawing.Size(121, 21);
            this.cmbKurye.TabIndex = 7;
            // 
            // dgvKargolar
            // 
            this.dgvKargolar.AllowUserToAddRows = false;
            this.dgvKargolar.AllowUserToDeleteRows = false;
            this.dgvKargolar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKargolar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKargolar.Location = new System.Drawing.Point(41, 466);
            this.dgvKargolar.Name = "dgvKargolar";
            this.dgvKargolar.ReadOnly = true;
            this.dgvKargolar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKargolar.Size = new System.Drawing.Size(618, 170);
            this.dgvKargolar.TabIndex = 8;
            this.dgvKargolar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKargolar_CellContentClick);
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(59, 421);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 9;
            this.btnEkle.Text = "EKLE";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(181, 420);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(75, 23);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(334, 420);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 11;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(478, 420);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(75, 23);
            this.btnListele.TabIndex = 12;
            this.btnListele.Text = "LİSTELE";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 13;
            this.label1.Text = "TAKİP NO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 14;
            this.label2.Text = "GÖNDERİCİ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "ALICI";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(41, 181);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "ÇIKIŞ ŞUBESİ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(41, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "VARIŞ ŞUBESİ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(41, 283);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 13);
            this.label6.TabIndex = 18;
            this.label6.Text = "KURYE";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(44, 323);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "DURUM";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(50, 387);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 13);
            this.label8.TabIndex = 20;
            this.label8.Text = "ÜCRET";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(38, 357);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 13);
            this.label9.TabIndex = 21;
            this.label9.Text = "AĞIRLIK";
            // 
            // cmbDurum
            // 
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Location = new System.Drawing.Point(181, 323);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(121, 21);
            this.cmbDurum.TabIndex = 22;
            // 
            // dtpGonderimTarihi
            // 
            this.dtpGonderimTarihi.Location = new System.Drawing.Point(404, 84);
            this.dtpGonderimTarihi.Name = "dtpGonderimTarihi";
            this.dtpGonderimTarihi.Size = new System.Drawing.Size(200, 20);
            this.dtpGonderimTarihi.TabIndex = 23;
            // 
            // dtpTahminiTeslim
            // 
            this.dtpTahminiTeslim.Location = new System.Drawing.Point(404, 200);
            this.dtpTahminiTeslim.Name = "dtpTahminiTeslim";
            this.dtpTahminiTeslim.Size = new System.Drawing.Size(200, 20);
            this.dtpTahminiTeslim.TabIndex = 24;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(401, 55);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(105, 13);
            this.label10.TabIndex = 25;
            this.label10.Text = "GÖNDERİM TARİHİ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(401, 172);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(133, 13);
            this.label11.TabIndex = 26;
            this.label11.Text = "TAHMİNİ TESLİM TARİHİ";
            // 
            // kargolar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 648);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dtpTahminiTeslim);
            this.Controls.Add(this.dtpGonderimTarihi);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.dgvKargolar);
            this.Controls.Add(this.cmbKurye);
            this.Controls.Add(this.cmbVarisSube);
            this.Controls.Add(this.cmbCikisSube);
            this.Controls.Add(this.cmbAlici);
            this.Controls.Add(this.cmbGonderici);
            this.Controls.Add(this.txtAgirlikKg);
            this.Controls.Add(this.txtUcret);
            this.Controls.Add(this.txtTakipNo);
            this.Name = "kargolar";
            this.Text = "kargolar";
            this.Load += new System.EventHandler(this.kargolar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKargolar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTakipNo;
        private System.Windows.Forms.TextBox txtUcret;
        private System.Windows.Forms.TextBox txtAgirlikKg;
        private System.Windows.Forms.ComboBox cmbGonderici;
        private System.Windows.Forms.ComboBox cmbAlici;
        private System.Windows.Forms.ComboBox cmbCikisSube;
        private System.Windows.Forms.ComboBox cmbVarisSube;
        private System.Windows.Forms.ComboBox cmbKurye;
        private System.Windows.Forms.DataGridView dgvKargolar;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.DateTimePicker dtpGonderimTarihi;
        private System.Windows.Forms.DateTimePicker dtpTahminiTeslim;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
    }
}