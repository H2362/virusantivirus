/*
 * MainForm.Designer.cs - Ana Form Tasarım Dosyası
 * 
 * Windows Forms tasarımcısı tarafından oluşturulan kod.
 * UI bileşenlerinin tanımları ve düzeni burada yapılır.
 */

namespace AntivirusDemo
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
        /// UI bileşenlerini başlatır - Designer tarafından otomatik çağrılır
        /// </summary>
        private void InitializeComponent()
        {
            // Ana panel
            this.panelTop = new Panel();
            this.panelButtons = new Panel();
            this.panelStatus = new Panel();

            // Üst panel kontrolleri
            this.lblTitle = new Label();
            this.lblSelectedPath = new Label();
            this.txtSelectedPath = new TextBox();
            this.btnSelectFolder = new Button();
            this.btnQuickScan = new Button();
            this.btnFullScan = new Button();
            this.btnCancelScan = new Button();

            // Progress ve durum
            this.progressBar = new ProgressBar();
            this.lblStatus = new Label();
            this.lblProgress = new Label();

            // DataGridView
            this.dgvResults = new DataGridView();

            // Alt butonlar
            this.btnQuarantine = new Button();
            this.btnDelete = new Button();
            this.btnRestore = new Button();
            this.btnViewQuarantine = new Button();
            this.btnViewLog = new Button();
            this.btnOpenLogsFolder = new Button();

            // Karantina tablosu
            this.dgvQuarantine = new DataGridView();
            this.tabControl = new TabControl();
            this.tabScanResults = new TabPage();
            this.tabQuarantine = new TabPage();

            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuarantine)).BeginInit();
            this.SuspendLayout();

            // ═══════════════════════════════════════════════════════════
            // BAŞLIK
            // ═══════════════════════════════════════════════════════════
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(0, 120, 215);
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(400, 30);
            this.lblTitle.Text = "🛡️ AV Lab Demo - Antivirüs Simülasyonu";

            // ═══════════════════════════════════════════════════════════
            // KLASÖR SEÇİMİ
            // ═══════════════════════════════════════════════════════════
            this.lblSelectedPath.AutoSize = true;
            this.lblSelectedPath.Location = new Point(20, 60);
            this.lblSelectedPath.Name = "lblSelectedPath";
            this.lblSelectedPath.Text = "Taranacak Klasör:";
            this.lblSelectedPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            this.txtSelectedPath.Location = new Point(130, 57);
            this.txtSelectedPath.Name = "txtSelectedPath";
            this.txtSelectedPath.Size = new Size(500, 25);
            this.txtSelectedPath.ReadOnly = true;
            this.txtSelectedPath.BackColor = Color.White;
            this.txtSelectedPath.Font = new Font("Segoe UI", 9F);

            this.btnSelectFolder.Location = new Point(640, 55);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new Size(100, 28);
            this.btnSelectFolder.Text = "📁 Seç...";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Font = new Font("Segoe UI", 9F);

            // ═══════════════════════════════════════════════════════════
            // TARAMA BUTONLARI
            // ═══════════════════════════════════════════════════════════
            this.btnQuickScan.Location = new Point(20, 95);
            this.btnQuickScan.Name = "btnQuickScan";
            this.btnQuickScan.Size = new Size(130, 35);
            this.btnQuickScan.Text = "⚡ Hızlı Tarama";
            this.btnQuickScan.UseVisualStyleBackColor = false;
            this.btnQuickScan.BackColor = Color.FromArgb(0, 120, 215);
            this.btnQuickScan.ForeColor = Color.White;
            this.btnQuickScan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnQuickScan.FlatStyle = FlatStyle.Flat;
            this.btnQuickScan.FlatAppearance.BorderSize = 0;

            this.btnFullScan.Location = new Point(160, 95);
            this.btnFullScan.Name = "btnFullScan";
            this.btnFullScan.Size = new Size(130, 35);
            this.btnFullScan.Text = "🔍 Tam Tarama";
            this.btnFullScan.UseVisualStyleBackColor = false;
            this.btnFullScan.BackColor = Color.FromArgb(0, 100, 180);
            this.btnFullScan.ForeColor = Color.White;
            this.btnFullScan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnFullScan.FlatStyle = FlatStyle.Flat;
            this.btnFullScan.FlatAppearance.BorderSize = 0;

            this.btnCancelScan.Location = new Point(300, 95);
            this.btnCancelScan.Name = "btnCancelScan";
            this.btnCancelScan.Size = new Size(100, 35);
            this.btnCancelScan.Text = "❌ İptal";
            this.btnCancelScan.UseVisualStyleBackColor = false;
            this.btnCancelScan.BackColor = Color.FromArgb(200, 50, 50);
            this.btnCancelScan.ForeColor = Color.White;
            this.btnCancelScan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnCancelScan.FlatStyle = FlatStyle.Flat;
            this.btnCancelScan.FlatAppearance.BorderSize = 0;
            this.btnCancelScan.Enabled = false;

            // ═══════════════════════════════════════════════════════════
            // PROGRESS BAR VE DURUM
            // ═══════════════════════════════════════════════════════════
            this.progressBar.Location = new Point(20, 140);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(720, 23);
            this.progressBar.Style = ProgressBarStyle.Continuous;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(20, 170);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Hazır";
            this.lblStatus.Font = new Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = Color.FromArgb(60, 60, 60);

            this.lblProgress.AutoSize = true;
            this.lblProgress.Location = new Point(640, 170);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Text = "";
            this.lblProgress.Font = new Font("Segoe UI", 9F);
            this.lblProgress.ForeColor = Color.FromArgb(60, 60, 60);

            // ═══════════════════════════════════════════════════════════
            // TAB CONTROL
            // ═══════════════════════════════════════════════════════════
            this.tabControl.Location = new Point(20, 200);
            this.tabControl.Name = "tabControl";
            this.tabControl.Size = new Size(720, 350);
            this.tabControl.Font = new Font("Segoe UI", 9F);

            // Tarama Sonuçları Tab
            this.tabScanResults.Location = new Point(4, 24);
            this.tabScanResults.Name = "tabScanResults";
            this.tabScanResults.Size = new Size(712, 322);
            this.tabScanResults.Text = "📊 Tarama Sonuçları";
            this.tabScanResults.UseVisualStyleBackColor = true;

            // Karantina Tab
            this.tabQuarantine.Location = new Point(4, 24);
            this.tabQuarantine.Name = "tabQuarantine";
            this.tabQuarantine.Size = new Size(712, 322);
            this.tabQuarantine.Text = "🔒 Karantina";
            this.tabQuarantine.UseVisualStyleBackColor = true;

            this.tabControl.Controls.Add(this.tabScanResults);
            this.tabControl.Controls.Add(this.tabQuarantine);

            // ═══════════════════════════════════════════════════════════
            // TARAMA SONUÇLARI DATAGRID
            // ═══════════════════════════════════════════════════════════
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResults.BackgroundColor = Color.White;
            this.dgvResults.BorderStyle = BorderStyle.None;
            this.dgvResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new Point(3, 3);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.Size = new Size(706, 270);
            this.dgvResults.Font = new Font("Segoe UI", 9F);
            this.dgvResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            this.dgvResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            this.dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvResults.EnableHeadersVisualStyles = false;
            this.dgvResults.MultiSelect = true;

            this.tabScanResults.Controls.Add(this.dgvResults);

            // Karantinaya Al butonu (tarama sonuçları altında)
            this.btnQuarantine.Location = new Point(3, 280);
            this.btnQuarantine.Name = "btnQuarantine";
            this.btnQuarantine.Size = new Size(140, 30);
            this.btnQuarantine.Text = "🔒 Karantinaya Al";
            this.btnQuarantine.UseVisualStyleBackColor = false;
            this.btnQuarantine.BackColor = Color.FromArgb(220, 100, 0);
            this.btnQuarantine.ForeColor = Color.White;
            this.btnQuarantine.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnQuarantine.FlatStyle = FlatStyle.Flat;
            this.btnQuarantine.FlatAppearance.BorderSize = 0;

            this.tabScanResults.Controls.Add(this.btnQuarantine);

            // Log Aç butonu
            this.btnViewLog.Location = new Point(150, 280);
            this.btnViewLog.Name = "btnViewLog";
            this.btnViewLog.Size = new Size(100, 30);
            this.btnViewLog.Text = "📄 Log Aç";
            this.btnViewLog.UseVisualStyleBackColor = true;
            this.btnViewLog.Font = new Font("Segoe UI", 9F);

            this.tabScanResults.Controls.Add(this.btnViewLog);

            // ═══════════════════════════════════════════════════════════
            // KARANTİNA DATAGRID
            // ═══════════════════════════════════════════════════════════
            this.dgvQuarantine.AllowUserToAddRows = false;
            this.dgvQuarantine.AllowUserToDeleteRows = false;
            this.dgvQuarantine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuarantine.BackgroundColor = Color.White;
            this.dgvQuarantine.BorderStyle = BorderStyle.None;
            this.dgvQuarantine.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvQuarantine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuarantine.Location = new Point(3, 3);
            this.dgvQuarantine.Name = "dgvQuarantine";
            this.dgvQuarantine.ReadOnly = true;
            this.dgvQuarantine.RowHeadersVisible = false;
            this.dgvQuarantine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuarantine.Size = new Size(706, 270);
            this.dgvQuarantine.Font = new Font("Segoe UI", 9F);
            this.dgvQuarantine.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            this.dgvQuarantine.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            this.dgvQuarantine.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvQuarantine.EnableHeadersVisualStyles = false;
            this.dgvQuarantine.MultiSelect = false;

            this.tabQuarantine.Controls.Add(this.dgvQuarantine);

            // Geri Yükle butonu
            this.btnRestore.Location = new Point(3, 280);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new Size(120, 30);
            this.btnRestore.Text = "♻️ Geri Yükle";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.BackColor = Color.FromArgb(0, 150, 80);
            this.btnRestore.ForeColor = Color.White;
            this.btnRestore.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRestore.FlatStyle = FlatStyle.Flat;
            this.btnRestore.FlatAppearance.BorderSize = 0;

            this.tabQuarantine.Controls.Add(this.btnRestore);

            // Sil butonu
            this.btnDelete.Location = new Point(130, 280);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(100, 30);
            this.btnDelete.Text = "🗑️ Sil";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.BackColor = Color.FromArgb(180, 30, 30);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;

            this.tabQuarantine.Controls.Add(this.btnDelete);

            // Karantina Klasörünü Aç
            this.btnViewQuarantine.Location = new Point(240, 280);
            this.btnViewQuarantine.Name = "btnViewQuarantine";
            this.btnViewQuarantine.Size = new Size(150, 30);
            this.btnViewQuarantine.Text = "📂 Klasörü Aç";
            this.btnViewQuarantine.UseVisualStyleBackColor = true;
            this.btnViewQuarantine.Font = new Font("Segoe UI", 9F);

            this.tabQuarantine.Controls.Add(this.btnViewQuarantine);

            // Yenile butonu
            this.btnRefreshQuarantine = new Button();
            this.btnRefreshQuarantine.Location = new Point(400, 280);
            this.btnRefreshQuarantine.Name = "btnRefreshQuarantine";
            this.btnRefreshQuarantine.Size = new Size(100, 30);
            this.btnRefreshQuarantine.Text = "🔄 Yenile";
            this.btnRefreshQuarantine.UseVisualStyleBackColor = true;
            this.btnRefreshQuarantine.Font = new Font("Segoe UI", 9F);

            this.tabQuarantine.Controls.Add(this.btnRefreshQuarantine);

            // ═══════════════════════════════════════════════════════════
            // ALT BUTONLAR
            // ═══════════════════════════════════════════════════════════
            this.btnOpenLogsFolder.Location = new Point(20, 560);
            this.btnOpenLogsFolder.Name = "btnOpenLogsFolder";
            this.btnOpenLogsFolder.Size = new Size(140, 30);
            this.btnOpenLogsFolder.Text = "📁 Log Klasörü";
            this.btnOpenLogsFolder.UseVisualStyleBackColor = true;
            this.btnOpenLogsFolder.Font = new Font("Segoe UI", 9F);

            // ═══════════════════════════════════════════════════════════
            // ANA FORM
            // ═══════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(760, 600);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSelectedPath);
            this.Controls.Add(this.txtSelectedPath);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.btnQuickScan);
            this.Controls.Add(this.btnFullScan);
            this.Controls.Add(this.btnCancelScan);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnOpenLogsFolder);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "AV Lab Demo - Eğitim Amaçlı Antivirüs Simülasyonu";

            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuarantine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Kontrol tanımları
        private Label lblTitle;
        private Label lblSelectedPath;
        private TextBox txtSelectedPath;
        private Button btnSelectFolder;
        private Button btnQuickScan;
        private Button btnFullScan;
        private Button btnCancelScan;
        private ProgressBar progressBar;
        private Label lblStatus;
        private Label lblProgress;
        private TabControl tabControl;
        private TabPage tabScanResults;
        private TabPage tabQuarantine;
        private DataGridView dgvResults;
        private DataGridView dgvQuarantine;
        private Button btnQuarantine;
        private Button btnDelete;
        private Button btnRestore;
        private Button btnViewQuarantine;
        private Button btnViewLog;
        private Button btnOpenLogsFolder;
        private Button btnRefreshQuarantine;
        private Panel panelTop;
        private Panel panelButtons;
        private Panel panelStatus;
    }
}
