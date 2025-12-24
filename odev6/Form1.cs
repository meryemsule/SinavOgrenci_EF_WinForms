using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data.Entity;
using System.Configuration;

namespace odev6
{
    public partial class Form1 : Form
    {
        // Use the generated context name from your model
        private dbSinavOgrenci_v2Entities db;

        // P/Invoke for cue banner (watermark) on TextBox
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, string lParam);

        private const int EM_SETCUEBANNER = 0x1501;

        public Form1()
        {
            InitializeComponent();
        }

        private void SetCue(TextBox tb, string cue, bool showWhenFocused = false)
        {
            if (tb == null || tb.IsDisposed) return;
            SendMessage(tb.Handle, EM_SETCUEBANNER, (IntPtr)(showWhenFocused ? 1 : 0), cue);
        }

        // Lazy DB initializer. If showError==false it fails silently (used during load).
        private bool EnsureDbInitialized(bool showError = true)
        {
            if (db != null) return true;
            try
            {
                db = new dbSinavOgrenci_v2Entities();

                // Populate comboboxes immediately after a successful context creation
                PopulateComboBoxes();

                return true;
            }
            catch (Exception ex)
            {
                db = null;
                if (showError)
                    MessageBox.Show("Veritabanına bağlanılamadı: " + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        // Populate combo boxes for Dersler and Kulüpler
        private void PopulateComboBoxes()
        {
            if (db == null) return;

            try
            {
                if (cmbDers != null)
                {
                    var dersList = db.TBLDERSLER
                        .Select(d => new { d.DERSID, d.DERSAD })
                        .ToList();
                    cmbDers.DataSource = dersList;
                    cmbDers.ValueMember = "DERSID";
                    cmbDers.DisplayMember = "DERSAD";
                    cmbDers.SelectedIndex = -1;

                    // ensure handler only once
                    cmbDers.SelectedIndexChanged -= cmbDers_SelectedIndexChanged;
                    cmbDers.SelectedIndexChanged += cmbDers_SelectedIndexChanged;
                }

                if (cmbKulup != null)
                {
                    var kulupList = db.TBLKULUPLER
                        .Select(k => new { k.KULUPID, k.KULUPAD })
                        .ToList();
                    cmbKulup.DataSource = kulupList;
                    cmbKulup.ValueMember = "KULUPID";
                    cmbKulup.DisplayMember = "KULUPAD";
                    cmbKulup.SelectedIndex = -1;

                    cmbKulup.SelectedIndexChanged -= cmbKulup_SelectedIndexChanged;
                    cmbKulup.SelectedIndexChanged += cmbKulup_SelectedIndexChanged;
                }
            }
            catch (Exception)
            {
                // Swallow exceptions here to avoid UI crash; the EnsureDbInitialized caller will show error as needed.
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Do NOT create the DbContext here — create lazily when a DB action is requested.
            // This prevents the startup "veritabanı bağlantısı yok" message and allows the form to open.

            // set cue banners (placeholder) for textboxes (safe to call even if textboxes are null)
            SetCue(txtSearchName, "Ara: Ad ile (live)", false);
            SetCue(txtOgrenciAd, "Öğrenci Ad");
            SetCue(txtOgrenciSoyad, "Öğrenci Soyad");
            SetCue(txtFotoYol, "Foto yol");
            SetCue(txtOgrenciID, "OgrenciID");

            // wire events that don't require DB creation here (controls created by Designer)
            if (dataGridView1 != null)
                dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;

            if (btnNotEkle != null)
                btnNotEkle.Click += btnNotEkle_Click;

            // Optionally try a silent init to prefill combos if DB is available without showing error
            EnsureDbInitialized(showError: false);
        }

        // ------------------------
        // Listing helper
        // ------------------------
        private void RefreshStudentGrid()
        {
            // Try silently to initialize DB the first time; if it fails, show empty grid but do not show error at load
            if (!EnsureDbInitialized(showError: false))
            {
                if (dataGridView1 != null)
                    dataGridView1.DataSource = null;
                return;
            }

            var q = db.TBLOGRENCI
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad, Kulup = o.TBLKULUPLER != null ? o.TBLKULUPLER.KULUPAD : null })
                .ToList();
            dataGridView1.DataSource = q;

            // hides the OgrenciFoto column if it exists
            if (dataGridView1.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == "OgrenciFoto"))
                dataGridView1.Columns["OgrenciFoto"].Visible = false;
        }

        private void btnListele_Click(object sender, EventArgs e) => RefreshStudentGrid();

        // ------------------------
        // Filtering & Sorting (Q19-Q25)
        // ------------------------

        // Q19 already implemented: txtSearchName_TextChanged filters by Contains.
        // Q20: Students ordered by name ascending
        private void ShowStudentsOrderedByNameAsc()
        {
            if (!EnsureDbInitialized()) return;

            var list = db.TBLOGRENCI
                .OrderBy(o => o.OgrenciAd)
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad })
                .ToList();
            dataGridView1.DataSource = list;
        }

        // Q21: Students ordered by surname descending
        private void ShowStudentsOrderedBySurnameDesc()
        {
            if (!EnsureDbInitialized()) return;

            var list = db.TBLOGRENCI
                .OrderByDescending(o => o.OgrenciSoyad)
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad })
                .ToList();
            dataGridView1.DataSource = list;
        }

        // Q22: Top 3 students (Take(3))
        private void ShowTop3Students()
        {
            if (!EnsureDbInitialized()) return;

            var list = db.TBLOGRENCI
                .OrderBy(o => o.OgrenciID)
                .Take(3)
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad })
                .ToList();
            dataGridView1.DataSource = list;
        }

        // Q23: Get student from OgrenciID textbox
        private void ShowStudentByIdFromTextbox()
        {
            if (!EnsureDbInitialized()) return;

            if (!int.TryParse(txtOgrenciID.Text, out int id))
            {
                MessageBox.Show("Geçerli bir OgrenciID giriniz.");
                return;
            }

            var student = db.TBLOGRENCI
                .Where(o => o.OgrenciID == id)
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad, o.OgrenciFoto })
                .FirstOrDefault();

            if (student == null)
            {
                MessageBox.Show("Öğrenci bulunamadı.");
                return;
            }

            dataGridView1.DataSource = new[] { student }.ToList();
        }

        // Q24: Students starting with "A"
        private void ShowStudentsStartingWithA()
        {
            if (!EnsureDbInitialized()) return;

            var list = db.TBLOGRENCI
                .Where(o => o.OgrenciAd.StartsWith("A"))
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad })
                .ToList();
            dataGridView1.DataSource = list;
        }

        // Q25: Students whose name ends with "n"
        private void ShowStudentsEndingWithN()
        {
            if (!EnsureDbInitialized()) return;

            var list = db.TBLOGRENCI
                .Where(o => o.OgrenciAd.EndsWith("n"))
                .Select(o => new { o.OgrenciID, o.OgrenciAd, o.OgrenciSoyad })
                .ToList();
            dataGridView1.DataSource = list;
        }

        // ------------------------
        // Aggregates (Q26-Q28)
        // ------------------------

        // Q26: sum of all SINAV1
        private void SumAllSinav1()
        {
            if (!EnsureDbInitialized()) return;

            var sum = db.TBLNOTLAR.Sum(n => (int?)n.SINAV1) ?? 0;
            MessageBox.Show($"SINAV1 toplamı: {sum}", "Toplam", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Q27: average of SINAV1 and show MessageBox
        private void AverageSinav1()
        {
            if (!EnsureDbInitialized()) return;

            var avg = db.TBLNOTLAR.Average(n => (double?)n.SINAV1) ?? 0.0;
            MessageBox.Show($"SINAV1 ortalaması: {Math.Round(avg, 2)}", "Ortalama", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Q28: students with SINAV1 above average
        private void StudentsWithSinav1AboveAverage()
        {
            if (!EnsureDbInitialized()) return;

            var avg = db.TBLNOTLAR.Average(n => (double?)n.SINAV1) ?? 0.0;
            var list = db.TBLNOTLAR
                .Where(n => n.SINAV1 != null && n.SINAV1 > (int)Math.Round(avg))
                .Select(n => new
                {
                    n.OGRENCI,
                    OgrenciAdi = n.TBLOGRENCI.OgrenciAd + " " + n.TBLOGRENCI.OgrenciSoyad,
                    SINAV1 = n.SINAV1
                })
                .ToList();
            dataGridView1.DataSource = list;
        }

        // ------------------------
        // Anonymous typing & Durum (Q29-Q30)
        // ------------------------

        // Q29: list in format { Öğrenci = Ad + Soyad, Ortalama, Durum = (DURUM ? "GEÇTİ" : "KALDI") }
        private void ShowNotesWithStatusText()
        {
            if (!EnsureDbInitialized()) return;

            var list = db.TBLNOTLAR
                .Select(n => new
                {
                    Ogrenci = n.TBLOGRENCI.OgrenciAd + " " + n.TBLOGRENCI.OgrenciSoyad,
                    Ders = n.TBLDERSLER.DERSAD,
                    Ortalama = n.ORTALAMA,
                    Durum = n.DURUM
                }).ToList();
            dataGridView1.DataSource = list;
        }

        // Q30: Show passed and failed lessons for a student separately
        private void ShowPassedAndFailedForStudent(int ogrenciId)
        {
            if (!EnsureDbInitialized()) return;

            var passed = db.TBLNOTLAR
                .Where(n => n.OGRENCI == ogrenciId && n.DURUM == true)
                .Select(n => new { n.NOTID, Ders = n.TBLDERSLER.DERSAD, n.ORTALAMA })
                .ToList();

            var failed = db.TBLNOTLAR
                .Where(n => n.OGRENCI == ogrenciId && (n.DURUM == false || n.DURUM == null))
                .Select(n => new { n.NOTID, Ders = n.TBLDERSLER.DERSAD, n.ORTALAMA })
                .ToList();

            // Show counts and set DataGridView to passed by default. You can call these separately if you want.
            MessageBox.Show($"Geçilen ders sayısı: {passed.Count}\nKalan ders sayısı: {failed.Count}", "Özet", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Optionally show passed list
            dataGridView1.DataSource = passed;
            // If you prefer to show failed instead, call: dataGridView1.DataSource = failed;
        }

        // ------------------------
        // Stored Procedure (SP) examples (Q30+) — SQL + EF usage
        // ------------------------

        // EF call example + error catching
        private void CallSp_NotEkleKontrollu(int ogrenciId, int dersId, int? s1, int? s2, int? s3)
        {
            if (!EnsureDbInitialized()) return;

            try
            {
                // Use Database.ExecuteSqlCommand to call stored proc - parameterize to avoid injection
                var sql = "EXEC sp_NotEkleKontrollu @OgrenciID,@DersID,@Sinav1,@Sinav2,@Sinav3";
                db.Database.ExecuteSqlCommand(sql,
                    new SqlParameter("@OgrenciID", ogrenciId),
                    new SqlParameter("@DersID", dersId),
                    new SqlParameter("@Sinav1", (object)s1 ?? DBNull.Value),
                    new SqlParameter("@Sinav2", (object)s2 ?? DBNull.Value),
                    new SqlParameter("@Sinav3", (object)s3 ?? DBNull.Value)
                );

                MessageBox.Show("SP başarıyla çalıştı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException sqlEx)
            {
                // EF wraps SQL exceptions in SqlException (or DbUpdateException with inner SqlException)
                MessageBox.Show("SP hata: " + sqlEx.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------
        // Transaction example (Q41)
        // ------------------------
        // Add student + 3 notes in one EF transaction
        private void AddStudentWithNotesTransaction(string ad, string soyad, string foto, int? kulupId, int[] dersIds, int?[][] sinavlar)
        {
            if (!EnsureDbInitialized()) return;

            if (dersIds == null || sinavlar == null || dersIds.Length != sinavlar.Length)
                throw new ArgumentException("dersIds ve sinavlar uyumlu olmalıdır.");

            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    // 1) add student
                    var yeni = new TBLOGRENCI { OgrenciAd = ad, OgrenciSoyad = soyad, OgrenciFoto = foto, KulupID = kulupId };
                    db.TBLOGRENCI.Add(yeni);
                    db.SaveChanges(); // Save to generate OgrenciID

                    // 2) add notes for each ders
                    for (int i = 0; i < dersIds.Length; i++)
                    {
                        int dersId = dersIds[i];
                        int? s1 = (sinavlar[i].Length > 0) ? sinavlar[i][0] : (int?)null;
                        int? s2 = (sinavlar[i].Length > 1) ? sinavlar[i][1] : (int?)null;
                        int? s3 = (sinavlar[i].Length > 2) ? sinavlar[i][2] : (int?)null;

                        // compute average
                        var scores = new[] { s1, s2, s3 }.Where(s => s.HasValue).Select(s => (double)s.Value).ToArray();
                        decimal? ort = null; bool durum = false;
                        if (scores.Length > 0)
                        {
                            var avg = scores.Average();
                            ort = Math.Round((decimal)avg, 2);
                            durum = avg >= 50.0;
                        }

                        var not = new TBLNOTLAR { DERS = dersId, OGRENCI = yeni.OgrenciID, SINAV1 = s1, SINAV2 = s2, SINAV3 = s3, ORTALAMA = ort, DURUM = durum };
                        db.TBLNOTLAR.Add(not);
                    }

                    // 3) final save
                    db.SaveChanges();
                    tx.Commit();
                    RefreshStudentGrid();
                    MessageBox.Show("Öğrenci ve notlar başarıyla eklendi (transaction).", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Transaction hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ------------------------
        // EntityState explanation (Q18)
        // ------------------------
        // In EF, EntityState indicates the tracking state of an entity in the context:
        // - Added: entity will be inserted when SaveChanges is called.
        // - Modified: entity has changes and will be updated on SaveChanges.
        // - Deleted: entity will be removed on SaveChanges.
        // - Unchanged: no changes detected.
        // - Detached: entity not tracked by the context.
        // When you call db.TBLOGRENCI.Add(entity) state becomes Added.
        // When you set properties on a tracked entity, EF marks it Modified automatically.
        // You can also set db.Entry(entity).State = EntityState.Modified to force update.

        // ------------------------
        // Utility: seed data if tables empty
        // ------------------------
        private void EnsureSeedData()
        {
            if (!EnsureDbInitialized()) return;

            // Dersler
            if (!db.TBLDERSLER.Any())
            {
                db.TBLDERSLER.Add(new TBLDERSLER { DERSAD = "Veri Tabanı" });
                db.TBLDERSLER.Add(new TBLDERSLER { DERSAD = "Programlama" });
                db.TBLDERSLER.Add(new TBLDERSLER { DERSAD = "Ağ Teknolojileri" });
            }

            // Kulüpler
            if (!db.TBLKULUPLER.Any())
            {
                db.TBLKULUPLER.Add(new TBLKULUPLER { KULUPAD = "Bilgisayar Topluluğu" });
                db.TBLKULUPLER.Add(new TBLKULUPLER { KULUPAD = "Robotik Kulübü" });
                db.TBLKULUPLER.Add(new TBLKULUPLER { KULUPAD = "Siber Güvenlik Kulübü" });
            }

            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seed eklenirken hata: " + ex.Message);
            }
        }

        // ------------------------
        // Existing handlers (kept) — Add/Update/Delete notes etc.
        // ------------------------

        private void btnListeDers_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            var derslerEf = db.TBLDERSLER
                .Select(d => new { d.DERSID, d.DERSAD })
                .ToList();
            dataGridView1.DataSource = derslerEf;

            var adoCount = GetDerslerCountWithAdo();
            MessageBox.Show($"EF returned {derslerEf.Count} rows. ADO.NET count query returned {adoCount}.",
                "EF vs ADO.NET", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private int GetDerslerCountWithAdo()
        {
            if (!EnsureDbInitialized()) return -1;

            try
            {
                var providerConn = db.Database.Connection.ConnectionString;
                using (var conn = new SqlConnection(providerConn))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.TBLDERSLER", conn))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return -1;
            }
        }

        private void btnListeNotlar_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            var notlar = db.TBLNOTLAR
                .Select(n => new
                {
                    n.NOTID,
                    DersID = n.DERS,
                    DersAd = n.TBLDERSLER.DERSAD,
                    n.SINAV1,
                    n.SINAV2,
                    n.SINAV3,
                    n.ORTALAMA,
                    Durum = n.DURUM,
                    OgrenciID = n.OGRENCI,
                    OgrenciAdiSoyadi = n.TBLOGRENCI.OgrenciAd + " " + n.TBLOGRENCI.OgrenciSoyad
                })
                .ToList();
            dataGridView1.DataSource = notlar;
        }

        private void cmbKulup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;
            if (cmbKulup.SelectedValue == null) return;
            if (!int.TryParse(cmbKulup.SelectedValue.ToString(), out int kulupId)) return;

            var members = db.TBLOGRENCI
                .Where(x => x.KulupID == kulupId)
                .Select(x => new
                {
                    x.OgrenciID,
                    x.OgrenciAd,
                    x.OgrenciSoyad,
                    KulupAd = x.TBLKULUPLER != null ? x.TBLKULUPLER.KULUPAD : null,
                    DersSayisi = x.TBLNOTLAR.Count()
                })
                .ToList();

            dataGridView1.DataSource = members;
        }

        private void cmbDers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;
            if (cmbDers.SelectedValue == null) return;
            if (!int.TryParse(cmbDers.SelectedValue.ToString(), out int dersId)) return;

            // populate students combobox for this course — exclude students who already have a note for this ders
            var studentsForSelection = db.TBLOGRENCI
                .Where(s => !db.TBLNOTLAR.Any(n => n.DERS == dersId && n.OGRENCI == s.OgrenciID))
                .Select(s => new { s.OgrenciID, FullName = s.OgrenciAd + " " + s.OgrenciSoyad })
                .ToList();

            cmbOgrenci.DataSource = studentsForSelection;
            cmbOgrenci.ValueMember = "OgrenciID";
            cmbOgrenci.DisplayMember = "FullName";
            cmbOgrenci.SelectedIndex = -1;

            var notes = db.TBLNOTLAR
                .Where(n => n.DERS == dersId)
                .Select(n => new
                {
                    n.NOTID,
                    OgrenciID = n.OGRENCI,
                    OgrenciAdiSoyadi = n.TBLOGRENCI.OgrenciAd + " " + n.TBLOGRENCI.OgrenciSoyad,
                    n.SINAV1,
                    n.SINAV2,
                    n.SINAV3,
                    ORTALAMA = n.ORTALAMA,
                    Durum = n.DURUM
                })
                .ToList();

            dataGridView1.DataSource = notes;

            // Summary statistics
            var total = notes.Count;
            var passed = notes.Count(n => n.Durum == true);
            var failed = notes.Count(n => n.Durum == false || n.Durum == null);
            var successPercent = total == 0 ? 0 : Math.Round(100.0 * passed / total, 2);

            var highest = notes.Where(n => n.ORTALAMA != null).OrderByDescending(n => n.ORTALAMA).FirstOrDefault();
            var highestAvg = highest?.ORTALAMA ?? 0;
            var topStudent = highest != null ? highest.OgrenciAdiSoyadi : "—";

            var summary = $"Ders ID: {dersId}\nToplam öğrenci: {total}\nGeçen: {passed}\nKalan: {failed}\nBaşarı %: {successPercent}\nEn yüksek ort: {highestAvg}\nEn iyi öğrenci: {topStudent}";
            MessageBox.Show(summary, "Ders Başarı Özeti", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!EnsureDbInitialized()) return;
            if (e.RowIndex < 0) return;
            var grid = dataGridView1;
            int ogrId = -1;
            if (grid.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == "OgrenciID"))
            {
                var cell = grid.Rows[e.RowIndex].Cells["OgrenciID"];
                if (cell?.Value != null && int.TryParse(cell.Value.ToString(), out int parsed)) ogrId = parsed;
            }
            else
            {
                foreach (DataGridViewCell cell in grid.Rows[e.RowIndex].Cells)
                {
                    if (cell.OwningColumn != null && cell.OwningColumn.HeaderText.Contains("OgrenciID") && int.TryParse(cell.Value?.ToString(), out int p))
                    {
                        ogrId = p;
                        break;
                    }
                }
            }

            if (ogrId <= 0)
            {
                MessageBox.Show("Bu satır için öğrenci kimliği bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowStudentOverallAverage(ogrId);
        }

        private void ShowStudentOverallAverage(int ogrenciId)
        {
            if (!EnsureDbInitialized()) return;

            var averages = db.TBLNOTLAR
                .Where(n => n.OGRENCI == ogrenciId && n.ORTALAMA != null)
                .Select(n => n.ORTALAMA)
                .ToList();

            if (averages.Count == 0)
            {
                MessageBox.Show("Bu öğrenciye ait not bilgisi bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var overall = Math.Round(averages.Average(a => (double)a.Value), 2);
            MessageBox.Show($"Öğrenci ID: {ogrenciId}\nGenel Ortalama: {overall}", "Genel Ortalama", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            var filter = txtSearchName.Text?.Trim();
            if (string.IsNullOrEmpty(filter))
            {
                RefreshStudentGrid();
                return;
            }

            var filtered = db.TBLOGRENCI
                .Where(o => o.OgrenciAd.Contains(filter))
                .Select(o => new
                {
                    o.OgrenciID,
                    o.OgrenciAd,
                    o.OgrenciSoyad,
                    KulupAd = o.TBLKULUPLER != null ? o.TBLKULUPLER.KULUPAD : null
                })
                .ToList();

            dataGridView1.DataSource = filtered;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            var ad = txtOgrenciAd.Text?.Trim();
            var soyad = txtOgrenciSoyad.Text?.Trim();
            var foto = txtFotoYol.Text?.Trim();
            int? kulupId = null;
            if (cmbKulup.SelectedValue != null && int.TryParse(cmbKulup.SelectedValue.ToString(), out int k))
                kulupId = k;

            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad))
            {
                MessageBox.Show("Ad ve Soyad gerekli.");
                return;
            }

            var yeni = new TBLOGRENCI
            {
                OgrenciAd = ad,
                OgrenciSoyad = soyad,
                OgrenciFoto = foto,
                KulupID = kulupId
            };

            try
            {
                db.TBLOGRENCI.Add(yeni);
                db.SaveChanges();
                RefreshStudentGrid(); // Q14: auto-refresh after add
                MessageBox.Show("Öğrenci eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;
            if (!int.TryParse(txtOgrenciID.Text, out int id)) { MessageBox.Show("Geçerli bir OgrenciID giriniz."); return; }

            var ogr = db.TBLOGRENCI.Find(id);
            if (ogr == null) { MessageBox.Show("Öğrenci bulunamadı."); return; }

            try
            {
                db.TBLOGRENCI.Remove(ogr);
                db.SaveChanges();
                RefreshStudentGrid();
                MessageBox.Show("Öğrenci silindi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;
            if (!int.TryParse(txtOgrenciID.Text, out int id)) { MessageBox.Show("Geçerli bir OgrenciID giriniz."); return; }

            var ogr = db.TBLOGRENCI.FirstOrDefault(o => o.OgrenciID == id);
            if (ogr == null) { MessageBox.Show("Öğrenci bulunamadı."); return; }

            ogr.OgrenciAd = txtOgrenciAd.Text?.Trim();
            ogr.OgrenciSoyad = txtOgrenciSoyad.Text?.Trim();
            ogr.OgrenciFoto = txtFotoYol.Text?.Trim();
            if (cmbKulup.SelectedValue != null && int.TryParse(cmbKulup.SelectedValue.ToString(), out int kId))
                ogr.KulupID = kId;

            try
            {
                db.SaveChanges();
                RefreshStudentGrid();
                MessageBox.Show("Güncelleme tamamlandı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata: " + ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            db?.Dispose();
            db = null;
        }

        // Adds a TBLNOTLAR record: computes average from non-null exams and sets DURUM (pass if >= 50)
        private void AddNote(int dersId, int ogrenciId, int? sinav1, int? sinav2, int? sinav3)
        {
            if (db == null) throw new InvalidOperationException("DB context not initialized.");

            var scores = new[] { sinav1, sinav2, sinav3 }.Where(s => s.HasValue).Select(s => (double)s.Value).ToArray();
            decimal? ort = null;
            bool durum = false;

            if (scores.Length > 0)
            {
                var avg = scores.Average();
                ort = Math.Round((decimal)avg, 2);
                durum = avg >= 50.0;
            }

            var not = new TBLNOTLAR
            {
                DERS = dersId,
                OGRENCI = ogrenciId,
                SINAV1 = sinav1,
                SINAV2 = sinav2,
                SINAV3 = sinav3,
                ORTALAMA = ort,
                DURUM = durum
            };

            try
            {
                db.TBLNOTLAR.Add(not);
                db.SaveChanges();
                MessageBox.Show("Not başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (cmbDers.SelectedValue != null && int.TryParse(cmbDers.SelectedValue.ToString(), out int sel) && sel == dersId)
                    cmbDers_SelectedIndexChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Not eklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNotEkle_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            if (cmbDers.SelectedValue == null) { MessageBox.Show("Önce ders seçiniz."); return; }
            if (cmbOgrenci.SelectedValue == null) { MessageBox.Show("Önce öğrenci seçiniz."); return; }
            if (!int.TryParse(cmbDers.SelectedValue.ToString(), out int dersId)) { MessageBox.Show("Geçerli ders seçimi yok."); return; }
            if (!int.TryParse(cmbOgrenci.SelectedValue.ToString(), out int ogrenciId)) { MessageBox.Show("Geçerli öğrenci seçimi yok."); return; }

            int? s1 = (int)nudSinav1.Value;
            int? s2 = (int)nudSinav2.Value;
            int? s3 = (int)nudSinav3.Value;

            var exists = db.TBLNOTLAR.Any(n => n.DERS == dersId && n.OGRENCI == ogrenciId);
            if (exists) { MessageBox.Show("Bu öğrenci için seçili derste zaten bir not kaydı mevcut.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            AddNote(dersId, ogrenciId, s1, s2, s3);
        }

        private void btnSortNameAsc_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; ShowStudentsOrderedByNameAsc(); }

        private void btnSortSurnameDesc_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; ShowStudentsOrderedBySurnameDesc(); }

        private void btnTop3_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; ShowTop3Students(); }

        private void btnSumSinav1_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; SumAllSinav1(); }

        private void btnAvgSinav1_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; AverageSinav1(); }

        private void btnAboveAvg_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; StudentsWithSinav1AboveAverage(); }

        private void btnNotesStatus_Click(object sender, EventArgs e) { if (!EnsureDbInitialized()) return; ShowNotesWithStatusText(); }

        private void btnPassedFailed_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            if (!int.TryParse(txtOgrenciID.Text, out int id))
            {
                MessageBox.Show("Geçerli bir OgrenciID giriniz (Passed/Failed).");
                return;
            }
            ShowPassedAndFailedForStudent(id);
        }

        private void btnCallSp_Click(object sender, EventArgs e)
        {
            if (!EnsureDbInitialized()) return;

            if (cmbDers.SelectedValue == null || cmbOgrenci.SelectedValue == null)
            {
                MessageBox.Show("SP çağrısı için önce ders ve öğrenci seçiniz.");
                return;
            }

            if (!int.TryParse(cmbDers.SelectedValue.ToString(), out int dersId) ||
                !int.TryParse(cmbOgrenci.SelectedValue.ToString(), out int ogrId))
            {
                MessageBox.Show("Geçerli seçim yok.");
                return;
            }

            int? s1 = (int)nudSinav1.Value;
            int? s2 = (int)nudSinav2.Value;
            int? s3 = (int)nudSinav3.Value;

            CallSp_NotEkleKontrollu(ogrId, dersId, s1, s2, s3);
        }

        private bool TryTestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!EnsureDbInitialized())
            {
                errorMessage = "DbContext oluşturulamadı.";
                return false;
            }

            try
            {
                db.Database.Connection.Open();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
            finally
            {
                try
                {
                    if (db.Database.Connection.State == ConnectionState.Open)
                        db.Database.Connection.Close();
                }
                catch { }
            }
        }

        private void lblSearchName_Click(object sender, EventArgs e)
        {

        }
    }
}