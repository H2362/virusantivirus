/*
 * MainForm.cs - Ana Form İş Mantığı
 * 
 * AV Lab Demo antivirüs uygulamasının ana formu.
 * Tarama, karantina ve log işlemlerini yönetir.
 * 
 * Özellikler:
 * - Klasör seçimi
 * - Hızlı/Tam tarama (async)
 * - Progress bar ile ilerleme gösterimi
 * - DataGrid ile sonuç gösterimi
 * - Karantina yönetimi
 * - Log görüntüleme
 */

using System.ComponentModel;
using AntivirusDemo.Models;
using AntivirusDemo.Services;

namespace AntivirusDemo
{
    /// <summary>
    /// Ana form sınıfı - Tüm UI mantığını içerir
    /// </summary>
    public partial class MainForm : Form
    {
        // Servis örnekleri
        private readonly ScannerService _scanner;
        private readonly QuarantineManager _quarantine;
        private readonly LogManager _logger;

        // Tarama iptal token'ı
        private CancellationTokenSource? _scanCancellation;

        // Tarama sonuçları (binding için)
        private BindingList<ScanResult> _scanResults;

        // Karantina kayıtları (binding için)
        private BindingList<QuarantineEntry> _quarantineEntries;

        // Tarama başlangıç zamanı
        private DateTime _scanStartTime;

        /// <summary>
        /// Constructor - Servisleri ve UI'ı başlatır
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            // Servisleri oluştur
            _scanner = new ScannerService();
            _quarantine = new QuarantineManager();
            _logger = new LogManager();

            // Binding listelerini oluştur
            _scanResults = new BindingList<ScanResult>();
            _quarantineEntries = new BindingList<QuarantineEntry>();

            // UI'ı hazırla
            SetupDataGridViews();
            SetupEventHandlers();
            RefreshQuarantineList();

            // Varsayılan klasörü ayarla
            SetDefaultScanPath();
        }

        /// <summary>
        /// DataGridView sütunlarını ayarlar
        /// </summary>
        private void SetupDataGridViews()
        {
            // Tarama sonuçları DataGrid
            dgvResults.AutoGenerateColumns = false;
            dgvResults.DataSource = _scanResults;

            dgvResults.Columns.Clear();
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FileName",
                HeaderText = "Dosya Adı",
                Width = 150
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FilePath",
                HeaderText = "Dosya Yolu",
                Width = 250
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusText",
                HeaderText = "Durum",
                Width = 100
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MethodText",
                HeaderText = "Tespit",
                Width = 80
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Details",
                HeaderText = "Detay",
                Width = 200
            });

            // Karantina DataGrid
            dgvQuarantine.AutoGenerateColumns = false;
            dgvQuarantine.DataSource = _quarantineEntries;

            dgvQuarantine.Columns.Clear();
            dgvQuarantine.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OriginalFileName",
                HeaderText = "Dosya Adı",
                Width = 150
            });
            dgvQuarantine.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OriginalPath",
                HeaderText = "Orijinal Yol",
                Width = 250
            });
            dgvQuarantine.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "QuarantineDateText",
                HeaderText = "Tarih",
                Width = 130
            });
            dgvQuarantine.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Reason",
                HeaderText = "Sebep",
                Width = 150
            });
            dgvQuarantine.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Visible = false
            });
        }

        /// <summary>
        /// Olay işleyicilerini bağlar
        /// </summary>
        private void SetupEventHandlers()
        {
            // Buton olayları
            btnSelectFolder.Click += BtnSelectFolder_Click;
            btnQuickScan.Click += BtnQuickScan_Click;
            btnFullScan.Click += BtnFullScan_Click;
            btnCancelScan.Click += BtnCancelScan_Click;
            btnQuarantine.Click += BtnQuarantine_Click;
            btnRestore.Click += BtnRestore_Click;
            btnDelete.Click += BtnDelete_Click;
            btnViewLog.Click += BtnViewLog_Click;
            btnViewQuarantine.Click += BtnViewQuarantine_Click;
            btnOpenLogsFolder.Click += BtnOpenLogsFolder_Click;
            btnRefreshQuarantine.Click += BtnRefreshQuarantine_Click;

            // DataGrid olayları
            dgvResults.CellFormatting += DgvResults_CellFormatting;
        }

        /// <summary>
        /// Varsayılan tarama klasörünü ayarlar
        /// </summary>
        private void SetDefaultScanPath()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string defaultPath = Path.Combine(desktopPath, "AV_DEMO", "infected_samples");
            
            if (Directory.Exists(defaultPath))
            {
                txtSelectedPath.Text = defaultPath;
            }
        }

        /// <summary>
        /// Klasör seçme butonu tıklandığında
        /// </summary>
        private void BtnSelectFolder_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Taranacak klasörü seçin",
                ShowNewFolderButton = false,
                UseDescriptionForTitle = true
            };

            // Mevcut yol varsa başlangıç olarak ayarla
            if (!string.IsNullOrEmpty(txtSelectedPath.Text) && Directory.Exists(txtSelectedPath.Text))
            {
                dialog.InitialDirectory = txtSelectedPath.Text;
            }
            else
            {
                dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            }

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtSelectedPath.Text = dialog.SelectedPath;
            }
        }

        /// <summary>
        /// Hızlı tarama butonu tıklandığında (sadece seçilen klasör)
        /// </summary>
        private async void BtnQuickScan_Click(object? sender, EventArgs e)
        {
            await StartScanAsync(includeSubfolders: false);
        }

        /// <summary>
        /// Tam tarama butonu tıklandığında (alt klasörler dahil)
        /// </summary>
        private async void BtnFullScan_Click(object? sender, EventArgs e)
        {
            await StartScanAsync(includeSubfolders: true);
        }

        /// <summary>
        /// Taramayı başlatır
        /// </summary>
        private async Task StartScanAsync(bool includeSubfolders)
        {
            // Klasör kontrolü
            string scanPath = txtSelectedPath.Text;
            if (string.IsNullOrEmpty(scanPath) || !Directory.Exists(scanPath))
            {
                MessageBox.Show(
                    "Lütfen geçerli bir klasör seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // UI'ı tarama moduna al
            SetScanningMode(true);

            // Sonuçları temizle
            _scanResults.Clear();

            // Tarama tipini belirle
            string scanType = includeSubfolders ? "Tam Tarama" : "Hızlı Tarama";

            // Log başlat
            _logger.StartNewScanLog(scanPath, scanType);
            _scanStartTime = DateTime.Now;

            // İptal token'ı oluştur
            _scanCancellation = new CancellationTokenSource();

            try
            {
                // İlerleme raporu
                var progress = new Progress<(int current, int total, string fileName)>(p =>
                {
                    // Progress bar güncelle
                    if (p.total > 0)
                    {
                        int percentage = (int)((double)p.current / p.total * 100);
                        progressBar.Value = Math.Min(percentage, 100);
                        lblProgress.Text = $"{p.current}/{p.total}";
                    }

                    // Durum mesajı
                    lblStatus.Text = $"Taraniyor: {p.fileName}";
                });

                // Async tarama başlat
                lblStatus.Text = "Tarama başlatılıyor...";
                var results = await _scanner.ScanFolderAsync(
                    scanPath,
                    includeSubfolders,
                    progress,
                    _scanCancellation.Token);

                // Sonuçları ekle
                foreach (var result in results)
                {
                    _scanResults.Add(result);
                }

                // Tarama süresi
                var duration = DateTime.Now - _scanStartTime;

                // Log sonuçlarını yaz
                _logger.LogScanResults(results.ToList());
                _logger.LogScanSummary(results.ToList(), duration);

                // Özet göster
                ShowScanSummary(results, duration);
            }
            catch (OperationCanceledException)
            {
                // Tarama iptal edildi
                lblStatus.Text = "Tarama iptal edildi.";
                _logger.LogLine("TARAMA KULLANICI TARAFINDAN İPTAL EDİLDİ.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Tarama sırasında hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblStatus.Text = "Hata oluştu.";
                _logger.LogLine($"HATA: {ex.Message}");
            }
            finally
            {
                // UI'ı normal moda al
                SetScanningMode(false);
                _scanCancellation?.Dispose();
                _scanCancellation = null;
            }
        }

        /// <summary>
        /// Tarama iptal butonu tıklandığında
        /// </summary>
        private void BtnCancelScan_Click(object? sender, EventArgs e)
        {
            _scanCancellation?.Cancel();
            lblStatus.Text = "İptal ediliyor...";
        }

        /// <summary>
        /// UI'ı tarama moduna alır/çıkarır
        /// </summary>
        private void SetScanningMode(bool scanning)
        {
            btnQuickScan.Enabled = !scanning;
            btnFullScan.Enabled = !scanning;
            btnSelectFolder.Enabled = !scanning;
            btnCancelScan.Enabled = scanning;
            btnQuarantine.Enabled = !scanning;

            if (scanning)
            {
                progressBar.Value = 0;
                lblProgress.Text = "";
            }
            else
            {
                progressBar.Value = 100;
            }
        }

        /// <summary>
        /// Tarama özetini gösterir
        /// </summary>
        private void ShowScanSummary(IEnumerable<ScanResult> results, TimeSpan duration)
        {
            int total = results.Count();
            int clean = results.Count(r => r.Status == FileStatus.Clean);
            int suspicious = results.Count(r => r.Status == FileStatus.Suspicious);
            int infected = results.Count(r => r.Status == FileStatus.Infected);

            string summary = $"Tarama tamamlandı. Toplam: {total}, " +
                           $"Temiz: {clean}, Şüpheli: {suspicious}, Enfekte: {infected} " +
                           $"(Süre: {duration.TotalSeconds:F1}s)";

            lblStatus.Text = summary;

            // Tehdit varsa uyarı göster
            if (infected > 0 || suspicious > 0)
            {
                MessageBox.Show(
                    $"🚨 DİKKAT!\n\n" +
                    $"Tespit edilen tehditler:\n" +
                    $"• Enfekte: {infected}\n" +
                    $"• Şüpheli: {suspicious}\n\n" +
                    $"Tehditli dosyaları karantinaya almak için 'Karantinaya Al' butonunu kullanın.",
                    "Tehdit Tespit Edildi",
                    MessageBoxButtons.OK,
                    infected > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
        }

        /// <summary>
        /// DataGrid hücre biçimlendirmesi (durum renklendirilmesi)
        /// </summary>
        private void DgvResults_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _scanResults.Count) return;

            var result = _scanResults[e.RowIndex];

            // Satır rengini duruma göre ayarla
            var row = dgvResults.Rows[e.RowIndex];
            
            switch (result.Status)
            {
                case FileStatus.Infected:
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                    break;
                case FileStatus.Suspicious:
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 220);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 100, 0);
                    break;
                case FileStatus.Clean:
                    row.DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(0, 100, 0);
                    break;
            }
        }

        /// <summary>
        /// Karantinaya al butonu tıklandığında
        /// </summary>
        private void BtnQuarantine_Click(object? sender, EventArgs e)
        {
            if (dgvResults.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Lütfen karantinaya alınacak dosyaları seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Sadece enfekte/şüpheli dosyaları al
            var selectedResults = new List<ScanResult>();
            foreach (DataGridViewRow row in dgvResults.SelectedRows)
            {
                if (row.DataBoundItem is ScanResult result && 
                    (result.Status == FileStatus.Infected || result.Status == FileStatus.Suspicious))
                {
                    selectedResults.Add(result);
                }
            }

            if (selectedResults.Count == 0)
            {
                MessageBox.Show(
                    "Seçili dosyalar arasında karantinaya alınacak tehdit yok.\n" +
                    "Sadece 'Enfekte' veya 'Şüpheli' dosyalar karantinaya alınabilir.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Onay iste
            var confirm = MessageBox.Show(
                $"{selectedResults.Count} dosya karantinaya alınacak.\nDevam etmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // Karantinaya al
            int successCount = 0;
            foreach (var result in selectedResults)
            {
                try
                {
                    var entry = _quarantine.QuarantineFile(result);
                    _logger.LogQuarantineAction(entry);
                    result.IsQuarantined = true;
                    successCount++;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Dosya karantinaya alınamadı:\n{result.FileName}\n\nHata: {ex.Message}",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

            // Sonuç mesajı
            MessageBox.Show(
                $"{successCount} dosya başarıyla karantinaya alındı.",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Karantina listesini yenile
            RefreshQuarantineList();

            // Tarama sonuçlarını yenile
            dgvResults.Refresh();
        }

        /// <summary>
        /// Geri yükle butonu tıklandığında
        /// </summary>
        private void BtnRestore_Click(object? sender, EventArgs e)
        {
            if (dgvQuarantine.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Lütfen geri yüklenecek dosyayı seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvQuarantine.SelectedRows[0];
            if (selectedRow.DataBoundItem is not QuarantineEntry entry) return;

            // Onay iste
            var confirm = MessageBox.Show(
                $"'{entry.OriginalFileName}' dosyası orijinal konumuna geri yüklenecek.\n\n" +
                $"⚠ Dikkat: Bu dosya tehlikeli olarak işaretlenmişti.\n\n" +
                $"Devam etmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _quarantine.RestoreFile(entry.Id);
                _logger.LogRestoreAction(entry.OriginalFileName, entry.OriginalPath);

                MessageBox.Show(
                    "Dosya başarıyla geri yüklendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshQuarantineList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dosya geri yüklenemedi:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sil butonu tıklandığında
        /// </summary>
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvQuarantine.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Lütfen silinecek dosyayı seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvQuarantine.SelectedRows[0];
            if (selectedRow.DataBoundItem is not QuarantineEntry entry) return;

            // Onay iste
            var confirm = MessageBox.Show(
                $"'{entry.OriginalFileName}' dosyası kalıcı olarak silinecek.\n\n" +
                $"⚠ Bu işlem geri alınamaz!\n\n" +
                $"Devam etmek istiyor musunuz?",
                "Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _quarantine.DeleteFile(entry.Id);
                _logger.LogDeleteAction(entry.OriginalFileName);

                MessageBox.Show(
                    "Dosya kalıcı olarak silindi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshQuarantineList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Dosya silinemedi:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Karantina listesini yeniler
        /// </summary>
        private void RefreshQuarantineList()
        {
            _quarantineEntries.Clear();
            var entries = _quarantine.GetAllEntries();
            foreach (var entry in entries)
            {
                _quarantineEntries.Add(entry);
            }

            // Tab başlığını güncelle
            tabQuarantine.Text = $"🔒 Karantina ({_quarantineEntries.Count})";
        }

        /// <summary>
        /// Karantina yenile butonu tıklandığında
        /// </summary>
        private void BtnRefreshQuarantine_Click(object? sender, EventArgs e)
        {
            RefreshQuarantineList();
            lblStatus.Text = "Karantina listesi yenilendi.";
        }

        /// <summary>
        /// Log aç butonu tıklandığında
        /// </summary>
        private void BtnViewLog_Click(object? sender, EventArgs e)
        {
            var logPath = _logger.GetCurrentLogPath();
            if (string.IsNullOrEmpty(logPath) || !File.Exists(logPath))
            {
                MessageBox.Show(
                    "Henüz bir tarama log dosyası oluşturulmadı.\n" +
                    "Önce bir tarama yapın.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _logger.OpenCurrentLog();
        }

        /// <summary>
        /// Karantina klasörünü aç butonu tıklandığında
        /// </summary>
        private void BtnViewQuarantine_Click(object? sender, EventArgs e)
        {
            _quarantine.OpenQuarantineFolder();
        }

        /// <summary>
        /// Log klasörünü aç butonu tıklandığında
        /// </summary>
        private void BtnOpenLogsFolder_Click(object? sender, EventArgs e)
        {
            _logger.OpenLogsFolder();
        }
    }
}
