namespace odev6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridView1;

        // Top action buttons
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnListeDers;
        private System.Windows.Forms.Button btnListeNotlar;

        // Query buttons (second row)
        private System.Windows.Forms.Button btnSortNameAsc;
        private System.Windows.Forms.Button btnSortSurnameDesc;
        private System.Windows.Forms.Button btnTop3;
        private System.Windows.Forms.Button btnSumSinav1;
        private System.Windows.Forms.Button btnAvgSinav1;
        private System.Windows.Forms.Button btnAboveAvg;

        // Student CRUD fields and buttons (third row)
        private System.Windows.Forms.Label lblOgrenciAd;
        private System.Windows.Forms.Label lblOgrenciSoyad;
        private System.Windows.Forms.Label lblFotoYol;
        private System.Windows.Forms.Label lblKulup;
        private System.Windows.Forms.TextBox txtOgrenciAd;
        private System.Windows.Forms.TextBox txtOgrenciSoyad;
        private System.Windows.Forms.TextBox txtFotoYol;
        private System.Windows.Forms.ComboBox cmbKulup;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Label lblOgrenciID;
        private System.Windows.Forms.TextBox txtOgrenciID;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;

        // Search box
        private System.Windows.Forms.Label lblSearchName;
        private System.Windows.Forms.TextBox txtSearchName;

        // Note-related controls (fourth row)
        private System.Windows.Forms.Label lblDers;
        private System.Windows.Forms.Label lblOgrenci;
        private System.Windows.Forms.Label lblSinav1;
        private System.Windows.Forms.Label lblSinav2;
        private System.Windows.Forms.Label lblSinav3;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.ComboBox cmbOgrenci;
        private System.Windows.Forms.NumericUpDown nudSinav1;
        private System.Windows.Forms.NumericUpDown nudSinav2;
        private System.Windows.Forms.NumericUpDown nudSinav3;
        private System.Windows.Forms.Button btnNotEkle;

        // Helper buttons (second row)
        private System.Windows.Forms.Button btnNotesStatus;
        private System.Windows.Forms.Button btnPassedFailed;
        private System.Windows.Forms.Button btnCallSp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnListeDers = new System.Windows.Forms.Button();
            this.btnListeNotlar = new System.Windows.Forms.Button();
            this.btnSortNameAsc = new System.Windows.Forms.Button();
            this.btnSortSurnameDesc = new System.Windows.Forms.Button();
            this.btnTop3 = new System.Windows.Forms.Button();
            this.btnSumSinav1 = new System.Windows.Forms.Button();
            this.btnAvgSinav1 = new System.Windows.Forms.Button();
            this.btnAboveAvg = new System.Windows.Forms.Button();
            this.lblSearchName = new System.Windows.Forms.Label();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.lblOgrenciAd = new System.Windows.Forms.Label();
            this.lblOgrenciSoyad = new System.Windows.Forms.Label();
            this.lblFotoYol = new System.Windows.Forms.Label();
            this.lblKulup = new System.Windows.Forms.Label();
            this.txtOgrenciAd = new System.Windows.Forms.TextBox();
            this.txtOgrenciSoyad = new System.Windows.Forms.TextBox();
            this.txtFotoYol = new System.Windows.Forms.TextBox();
            this.cmbKulup = new System.Windows.Forms.ComboBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lblOgrenciID = new System.Windows.Forms.Label();
            this.txtOgrenciID = new System.Windows.Forms.TextBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.lblDers = new System.Windows.Forms.Label();
            this.lblOgrenci = new System.Windows.Forms.Label();
            this.lblSinav1 = new System.Windows.Forms.Label();
            this.lblSinav2 = new System.Windows.Forms.Label();
            this.lblSinav3 = new System.Windows.Forms.Label();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox();
            this.nudSinav1 = new System.Windows.Forms.NumericUpDown();
            this.nudSinav2 = new System.Windows.Forms.NumericUpDown();
            this.nudSinav3 = new System.Windows.Forms.NumericUpDown();
            this.btnNotEkle = new System.Windows.Forms.Button();
            this.btnNotesStatus = new System.Windows.Forms.Button();
            this.btnPassedFailed = new System.Windows.Forms.Button();
            this.btnCallSp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSinav1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSinav2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSinav3)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Location = new System.Drawing.Point(12, 236);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(876, 360);
            this.dataGridView1.TabIndex = 38;
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(7, 1);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(120, 30);
            this.btnListele.TabIndex = 0;
            this.btnListele.Text = "Listele (Öğrenci)";
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnListeDers
            // 
            this.btnListeDers.Location = new System.Drawing.Point(135, 1);
            this.btnListeDers.Name = "btnListeDers";
            this.btnListeDers.Size = new System.Drawing.Size(120, 30);
            this.btnListeDers.TabIndex = 1;
            this.btnListeDers.Text = "Dersleri Listele";
            this.btnListeDers.Click += new System.EventHandler(this.btnListeDers_Click);
            // 
            // btnListeNotlar
            // 
            this.btnListeNotlar.Location = new System.Drawing.Point(263, 1);
            this.btnListeNotlar.Name = "btnListeNotlar";
            this.btnListeNotlar.Size = new System.Drawing.Size(120, 30);
            this.btnListeNotlar.TabIndex = 2;
            this.btnListeNotlar.Text = "Notları Listele";
            this.btnListeNotlar.Click += new System.EventHandler(this.btnListeNotlar_Click);
            // 
            // btnSortNameAsc
            // 
            this.btnSortNameAsc.Location = new System.Drawing.Point(7, 39);
            this.btnSortNameAsc.Name = "btnSortNameAsc";
            this.btnSortNameAsc.Size = new System.Drawing.Size(110, 28);
            this.btnSortNameAsc.TabIndex = 5;
            this.btnSortNameAsc.Text = "Sort Name ↑";
            this.btnSortNameAsc.Click += new System.EventHandler(this.btnSortNameAsc_Click);
            // 
            // btnSortSurnameDesc
            // 
            this.btnSortSurnameDesc.Location = new System.Drawing.Point(125, 39);
            this.btnSortSurnameDesc.Name = "btnSortSurnameDesc";
            this.btnSortSurnameDesc.Size = new System.Drawing.Size(120, 28);
            this.btnSortSurnameDesc.TabIndex = 6;
            this.btnSortSurnameDesc.Text = "Sort Surname ↓";
            this.btnSortSurnameDesc.Click += new System.EventHandler(this.btnSortSurnameDesc_Click);
            // 
            // btnTop3
            // 
            this.btnTop3.Location = new System.Drawing.Point(253, 39);
            this.btnTop3.Name = "btnTop3";
            this.btnTop3.Size = new System.Drawing.Size(80, 28);
            this.btnTop3.TabIndex = 7;
            this.btnTop3.Text = "Top 3";
            this.btnTop3.Click += new System.EventHandler(this.btnTop3_Click);
            // 
            // btnSumSinav1
            // 
            this.btnSumSinav1.Location = new System.Drawing.Point(341, 39);
            this.btnSumSinav1.Name = "btnSumSinav1";
            this.btnSumSinav1.Size = new System.Drawing.Size(110, 28);
            this.btnSumSinav1.TabIndex = 8;
            this.btnSumSinav1.Text = "Sum SINAV1";
            this.btnSumSinav1.Click += new System.EventHandler(this.btnSumSinav1_Click);
            // 
            // btnAvgSinav1
            // 
            this.btnAvgSinav1.Location = new System.Drawing.Point(457, 39);
            this.btnAvgSinav1.Name = "btnAvgSinav1";
            this.btnAvgSinav1.Size = new System.Drawing.Size(110, 28);
            this.btnAvgSinav1.TabIndex = 9;
            this.btnAvgSinav1.Text = "Avg SINAV1";
            this.btnAvgSinav1.Click += new System.EventHandler(this.btnAvgSinav1_Click);
            // 
            // btnAboveAvg
            // 
            this.btnAboveAvg.Location = new System.Drawing.Point(573, 39);
            this.btnAboveAvg.Name = "btnAboveAvg";
            this.btnAboveAvg.Size = new System.Drawing.Size(120, 28);
            this.btnAboveAvg.TabIndex = 10;
            this.btnAboveAvg.Text = "SINAV1 > Avg";
            this.btnAboveAvg.Click += new System.EventHandler(this.btnAboveAvg_Click);
            // 
            // lblSearchName
            // 
            this.lblSearchName.Location = new System.Drawing.Point(541, 8);
            this.lblSearchName.Name = "lblSearchName";
            this.lblSearchName.Size = new System.Drawing.Size(80, 18);
            this.lblSearchName.TabIndex = 3;
            this.lblSearchName.Text = "Ara (Ad):";
            this.lblSearchName.Click += new System.EventHandler(this.lblSearchName_Click);
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(615, 6);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(260, 22);
            this.txtSearchName.TabIndex = 4;
            this.txtSearchName.TextChanged += new System.EventHandler(this.txtSearchName_TextChanged);
            // 
            // lblOgrenciAd
            // 
            this.lblOgrenciAd.Location = new System.Drawing.Point(12, 70);
            this.lblOgrenciAd.Name = "lblOgrenciAd";
            this.lblOgrenciAd.Size = new System.Drawing.Size(100, 16);
            this.lblOgrenciAd.TabIndex = 13;
            this.lblOgrenciAd.Text = "Öğrenci Adı";
            // 
            // lblOgrenciSoyad
            // 
            this.lblOgrenciSoyad.Location = new System.Drawing.Point(200, 70);
            this.lblOgrenciSoyad.Name = "lblOgrenciSoyad";
            this.lblOgrenciSoyad.Size = new System.Drawing.Size(100, 16);
            this.lblOgrenciSoyad.TabIndex = 15;
            this.lblOgrenciSoyad.Text = "Öğrenci Soyadı";
            // 
            // lblFotoYol
            // 
            this.lblFotoYol.Location = new System.Drawing.Point(388, 70);
            this.lblFotoYol.Name = "lblFotoYol";
            this.lblFotoYol.Size = new System.Drawing.Size(100, 16);
            this.lblFotoYol.TabIndex = 17;
            this.lblFotoYol.Text = "Foto Yolu";
            // 
            // lblKulup
            // 
            this.lblKulup.Location = new System.Drawing.Point(616, 70);
            this.lblKulup.Name = "lblKulup";
            this.lblKulup.Size = new System.Drawing.Size(100, 16);
            this.lblKulup.TabIndex = 19;
            this.lblKulup.Text = "Kulüp";
            // 
            // txtOgrenciAd
            // 
            this.txtOgrenciAd.Location = new System.Drawing.Point(12, 90);
            this.txtOgrenciAd.Name = "txtOgrenciAd";
            this.txtOgrenciAd.Size = new System.Drawing.Size(180, 22);
            this.txtOgrenciAd.TabIndex = 14;
            // 
            // txtOgrenciSoyad
            // 
            this.txtOgrenciSoyad.Location = new System.Drawing.Point(200, 90);
            this.txtOgrenciSoyad.Name = "txtOgrenciSoyad";
            this.txtOgrenciSoyad.Size = new System.Drawing.Size(180, 22);
            this.txtOgrenciSoyad.TabIndex = 16;
            // 
            // txtFotoYol
            // 
            this.txtFotoYol.Location = new System.Drawing.Point(388, 90);
            this.txtFotoYol.Name = "txtFotoYol";
            this.txtFotoYol.Size = new System.Drawing.Size(220, 22);
            this.txtFotoYol.TabIndex = 18;
            // 
            // cmbKulup
            // 
            this.cmbKulup.AutoCompleteCustomSource.AddRange(new string[] {
            "Tiyatro kulübü",
            "Müzik kulubü",
            "Spor kulubü",
            "Yapay zeka kulübü"});
            this.cmbKulup.Location = new System.Drawing.Point(616, 90);
            this.cmbKulup.Name = "cmbKulup";
            this.cmbKulup.Size = new System.Drawing.Size(160, 24);
            this.cmbKulup.TabIndex = 20;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(786, 88);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(100, 28);
            this.btnEkle.TabIndex = 21;
            this.btnEkle.Text = "Öğrenci Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // lblOgrenciID
            // 
            this.lblOgrenciID.Location = new System.Drawing.Point(16, 113);
            this.lblOgrenciID.Name = "lblOgrenciID";
            this.lblOgrenciID.Size = new System.Drawing.Size(80, 16);
            this.lblOgrenciID.TabIndex = 22;
            this.lblOgrenciID.Text = "Öğrenci ID";
            // 
            // txtOgrenciID
            // 
            this.txtOgrenciID.Location = new System.Drawing.Point(12, 129);
            this.txtOgrenciID.Name = "txtOgrenciID";
            this.txtOgrenciID.Size = new System.Drawing.Size(100, 22);
            this.txtOgrenciID.TabIndex = 23;
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(122, 129);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(90, 28);
            this.btnSil.TabIndex = 24;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(218, 129);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(120, 28);
            this.btnGuncelle.TabIndex = 25;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // lblDers
            // 
            this.lblDers.Location = new System.Drawing.Point(11, 160);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new System.Drawing.Size(40, 16);
            this.lblDers.TabIndex = 26;
            this.lblDers.Text = "Ders";
            // 
            // lblOgrenci
            // 
            this.lblOgrenci.Location = new System.Drawing.Point(241, 160);
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Size = new System.Drawing.Size(60, 16);
            this.lblOgrenci.TabIndex = 28;
            this.lblOgrenci.Text = "Öğrenci";
            // 
            // lblSinav1
            // 
            this.lblSinav1.Location = new System.Drawing.Point(511, 158);
            this.lblSinav1.Name = "lblSinav1";
            this.lblSinav1.Size = new System.Drawing.Size(40, 16);
            this.lblSinav1.TabIndex = 30;
            this.lblSinav1.Text = "S1";
            // 
            // lblSinav2
            // 
            this.lblSinav2.Location = new System.Drawing.Point(581, 158);
            this.lblSinav2.Name = "lblSinav2";
            this.lblSinav2.Size = new System.Drawing.Size(40, 16);
            this.lblSinav2.TabIndex = 32;
            this.lblSinav2.Text = "S2";
            // 
            // lblSinav3
            // 
            this.lblSinav3.Location = new System.Drawing.Point(651, 158);
            this.lblSinav3.Name = "lblSinav3";
            this.lblSinav3.Size = new System.Drawing.Size(40, 16);
            this.lblSinav3.TabIndex = 34;
            this.lblSinav3.Text = "S3";
            // 
            // cmbDers
            // 
            this.cmbDers.AutoCompleteCustomSource.AddRange(new string[] {
            "Algoritma",
            "Bilgisayar Ağları",
            "Programlama",
            "Sistem Yazılımı"});
            this.cmbDers.Location = new System.Drawing.Point(14, 179);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(220, 24);
            this.cmbDers.TabIndex = 27;
            // 
            // cmbOgrenci
            // 
            this.cmbOgrenci.Location = new System.Drawing.Point(244, 179);
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Size = new System.Drawing.Size(260, 24);
            this.cmbOgrenci.TabIndex = 29;
            // 
            // nudSinav1
            // 
            this.nudSinav1.Location = new System.Drawing.Point(514, 179);
            this.nudSinav1.Name = "nudSinav1";
            this.nudSinav1.Size = new System.Drawing.Size(60, 22);
            this.nudSinav1.TabIndex = 31;
            // 
            // nudSinav2
            // 
            this.nudSinav2.Location = new System.Drawing.Point(584, 179);
            this.nudSinav2.Name = "nudSinav2";
            this.nudSinav2.Size = new System.Drawing.Size(60, 22);
            this.nudSinav2.TabIndex = 33;
            // 
            // nudSinav3
            // 
            this.nudSinav3.Location = new System.Drawing.Point(654, 179);
            this.nudSinav3.Name = "nudSinav3";
            this.nudSinav3.Size = new System.Drawing.Size(60, 22);
            this.nudSinav3.TabIndex = 35;
            // 
            // btnNotEkle
            // 
            this.btnNotEkle.Location = new System.Drawing.Point(734, 177);
            this.btnNotEkle.Name = "btnNotEkle";
            this.btnNotEkle.Size = new System.Drawing.Size(154, 28);
            this.btnNotEkle.TabIndex = 36;
            this.btnNotEkle.Text = "Not Ekle (Derse Özel)";
            this.btnNotEkle.Click += new System.EventHandler(this.btnNotEkle_Click);
            // 
            // btnNotesStatus
            // 
            this.btnNotesStatus.Location = new System.Drawing.Point(701, 39);
            this.btnNotesStatus.Name = "btnNotesStatus";
            this.btnNotesStatus.Size = new System.Drawing.Size(120, 28);
            this.btnNotesStatus.TabIndex = 11;
            this.btnNotesStatus.Text = "Notes Status";
            this.btnNotesStatus.Click += new System.EventHandler(this.btnNotesStatus_Click);
            // 
            // btnPassedFailed
            // 
            this.btnPassedFailed.Location = new System.Drawing.Point(827, 39);
            this.btnPassedFailed.Name = "btnPassedFailed";
            this.btnPassedFailed.Size = new System.Drawing.Size(60, 28);
            this.btnPassedFailed.TabIndex = 12;
            this.btnPassedFailed.Text = "P/F";
            this.btnPassedFailed.Click += new System.EventHandler(this.btnPassedFailed_Click);
            // 
            // btnCallSp
            // 
            this.btnCallSp.Location = new System.Drawing.Point(15, 208);
            this.btnCallSp.Name = "btnCallSp";
            this.btnCallSp.Size = new System.Drawing.Size(160, 26);
            this.btnCallSp.TabIndex = 37;
            this.btnCallSp.Text = "Call SP (NotEkleKont)";
            this.btnCallSp.Click += new System.EventHandler(this.btnCallSp_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.btnListeDers);
            this.Controls.Add(this.btnListeNotlar);
            this.Controls.Add(this.lblSearchName);
            this.Controls.Add(this.txtSearchName);
            this.Controls.Add(this.btnSortNameAsc);
            this.Controls.Add(this.btnSortSurnameDesc);
            this.Controls.Add(this.btnTop3);
            this.Controls.Add(this.btnSumSinav1);
            this.Controls.Add(this.btnAvgSinav1);
            this.Controls.Add(this.btnAboveAvg);
            this.Controls.Add(this.btnNotesStatus);
            this.Controls.Add(this.btnPassedFailed);
            this.Controls.Add(this.lblOgrenciAd);
            this.Controls.Add(this.txtOgrenciAd);
            this.Controls.Add(this.lblOgrenciSoyad);
            this.Controls.Add(this.txtOgrenciSoyad);
            this.Controls.Add(this.lblFotoYol);
            this.Controls.Add(this.txtFotoYol);
            this.Controls.Add(this.lblKulup);
            this.Controls.Add(this.cmbKulup);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.lblOgrenciID);
            this.Controls.Add(this.txtOgrenciID);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.lblDers);
            this.Controls.Add(this.cmbDers);
            this.Controls.Add(this.lblOgrenci);
            this.Controls.Add(this.cmbOgrenci);
            this.Controls.Add(this.lblSinav1);
            this.Controls.Add(this.nudSinav1);
            this.Controls.Add(this.lblSinav2);
            this.Controls.Add(this.nudSinav2);
            this.Controls.Add(this.lblSinav3);
            this.Controls.Add(this.nudSinav3);
            this.Controls.Add(this.btnNotEkle);
            this.Controls.Add(this.btnCallSp);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Öğrenci Yönetimi - dbSinavOgrenci";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSinav1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSinav2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSinav3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}