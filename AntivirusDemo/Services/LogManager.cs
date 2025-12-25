/*
 * LogManager.cs - Log Yönetim Servisi
 * 
 * Tarama sonuçlarını ve işlemleri log dosyalarına kaydeder.
 * Log Klasörü: %LocalAppData%\AV_Lab_Demo\Logs\
 */

using System.Text;
using AntivirusDemo.Models;

namespace AntivirusDemo.Services
{
    /// <summary>
    /// Log yönetim servisi
    /// </summary>
    public class LogManager
    {
        // Log klasörü yolu
        private readonly string _logsPath;
        
        // Geçerli log dosyası yolu
        private string? _currentLogPath;

        /// <summary>
        /// Constructor - Log klasörünü hazırlar
        /// </summary>
        public LogManager()
        {
            // Log klasörünü kullanıcı AppData altında oluştur
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _logsPath = Path.Combine(localAppData, "AV_Lab_Demo", "Logs");

            // Klasörü oluştur
            EnsureLogsDirectory();
        }

        /// <summary>
        /// Log klasörünün var olduğundan emin olur
        /// </summary>
        private void EnsureLogsDirectory()
        {
            if (!Directory.Exists(_logsPath))
            {
                Directory.CreateDirectory(_logsPath);
            }
        }

        /// <summary>
        /// Log klasörü yolunu döndürür
        /// </summary>
        public string GetLogsPath() => _logsPath;

        /// <summary>
        /// Geçerli log dosyası yolunu döndürür
        /// </summary>
        public string? GetCurrentLogPath() => _currentLogPath;

        /// <summary>
        /// Yeni tarama log dosyası oluşturur
        /// </summary>
        /// <param name="scanPath">Taranan klasör yolu</param>
        /// <param name="scanType">Tarama tipi (Hızlı/Tam)</param>
        /// <returns>Log dosyası yolu</returns>
        public string StartNewScanLog(string scanPath, string scanType)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
            string logFileName = $"scan_{timestamp}.txt";
            _currentLogPath = Path.Combine(_logsPath, logFileName);

            var sb = new StringBuilder();
            sb.AppendLine("═══════════════════════════════════════════════════════════════════");
            sb.AppendLine("                    AV Lab Demo - Tarama Raporu                    ");
            sb.AppendLine("═══════════════════════════════════════════════════════════════════");
            sb.AppendLine();
            sb.AppendLine($"Tarama Tarihi     : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine($"Tarama Tipi       : {scanType}");
            sb.AppendLine($"Taranan Klasör    : {scanPath}");
            sb.AppendLine();
            sb.AppendLine("───────────────────────────────────────────────────────────────────");
            sb.AppendLine("TARAMA BAŞLADI");
            sb.AppendLine("───────────────────────────────────────────────────────────────────");
            sb.AppendLine();

            File.WriteAllText(_currentLogPath, sb.ToString());

            return _currentLogPath;
        }

        /// <summary>
        /// Log dosyasına satır ekler
        /// </summary>
        public void LogLine(string message)
        {
            if (_currentLogPath != null)
            {
                File.AppendAllText(_currentLogPath, message + Environment.NewLine);
            }
        }

        /// <summary>
        /// Tarama sonuçlarını log'a yazar
        /// </summary>
        public void LogScanResults(List<ScanResult> results)
        {
            if (_currentLogPath == null) return;

            var sb = new StringBuilder();

            // Tüm sonuçları listele
            sb.AppendLine("DOSYA DETAYLARI:");
            sb.AppendLine();

            foreach (var result in results)
            {
                string statusIcon = result.Status switch
                {
                    FileStatus.Clean => "[✓]",
                    FileStatus.Suspicious => "[⚠]",
                    FileStatus.Infected => "[✗]",
                    _ => "[?]"
                };

                sb.AppendLine($"{statusIcon} {result.FileName}");
                sb.AppendLine($"    Yol    : {result.FilePath}");
                sb.AppendLine($"    Durum  : {result.StatusText}");
                sb.AppendLine($"    Yöntem : {result.MethodText}");
                sb.AppendLine($"    Detay  : {result.Details}");
                sb.AppendLine($"    Hash   : {result.FileHash}");
                sb.AppendLine();
            }

            File.AppendAllText(_currentLogPath, sb.ToString());
        }

        /// <summary>
        /// Tarama özetini log'a yazar
        /// </summary>
        public void LogScanSummary(List<ScanResult> results, TimeSpan duration)
        {
            if (_currentLogPath == null) return;

            int totalFiles = results.Count;
            int cleanFiles = results.Count(r => r.Status == FileStatus.Clean);
            int suspiciousFiles = results.Count(r => r.Status == FileStatus.Suspicious);
            int infectedFiles = results.Count(r => r.Status == FileStatus.Infected);

            var sb = new StringBuilder();
            sb.AppendLine();
            sb.AppendLine("───────────────────────────────────────────────────────────────────");
            sb.AppendLine("TARAMA TAMAMLANDI");
            sb.AppendLine("───────────────────────────────────────────────────────────────────");
            sb.AppendLine();
            sb.AppendLine("ÖZET:");
            sb.AppendLine($"  Toplam Dosya    : {totalFiles}");
            sb.AppendLine($"  Temiz           : {cleanFiles}");
            sb.AppendLine($"  Şüpheli         : {suspiciousFiles}");
            sb.AppendLine($"  Enfekte         : {infectedFiles}");
            sb.AppendLine();
            sb.AppendLine($"  Tarama Süresi   : {duration.TotalSeconds:F2} saniye");
            sb.AppendLine($"  Bitiş Zamanı    : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("═══════════════════════════════════════════════════════════════════");

            File.AppendAllText(_currentLogPath, sb.ToString());
        }

        /// <summary>
        /// Karantina işlemini log'a yazar
        /// </summary>
        public void LogQuarantineAction(QuarantineEntry entry)
        {
            string logLine = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] KARANTİNA: {entry.OriginalFileName} -> {entry.QuarantinePath}";
            
            if (_currentLogPath != null)
            {
                File.AppendAllText(_currentLogPath, logLine + Environment.NewLine);
            }

            // Ayrı bir karantina log dosyasına da yaz
            string quarantineLogPath = Path.Combine(_logsPath, "quarantine_history.txt");
            File.AppendAllText(quarantineLogPath, logLine + Environment.NewLine);
        }

        /// <summary>
        /// Geri yükleme işlemini log'a yazar
        /// </summary>
        public void LogRestoreAction(string fileName, string path)
        {
            string logLine = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] GERİ YÜKLEME: {fileName} -> {path}";
            
            string quarantineLogPath = Path.Combine(_logsPath, "quarantine_history.txt");
            File.AppendAllText(quarantineLogPath, logLine + Environment.NewLine);
        }

        /// <summary>
        /// Silme işlemini log'a yazar
        /// </summary>
        public void LogDeleteAction(string fileName)
        {
            string logLine = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] SİLME: {fileName} kalıcı olarak silindi";
            
            string quarantineLogPath = Path.Combine(_logsPath, "quarantine_history.txt");
            File.AppendAllText(quarantineLogPath, logLine + Environment.NewLine);
        }

        /// <summary>
        /// Log dosyasını Windows Notepad'de açar
        /// </summary>
        public void OpenCurrentLog()
        {
            if (_currentLogPath != null && File.Exists(_currentLogPath))
            {
                System.Diagnostics.Process.Start("notepad.exe", _currentLogPath);
            }
        }

        /// <summary>
        /// Log klasörünü Windows Explorer'da açar
        /// </summary>
        public void OpenLogsFolder()
        {
            if (Directory.Exists(_logsPath))
            {
                System.Diagnostics.Process.Start("explorer.exe", _logsPath);
            }
        }

        /// <summary>
        /// Mevcut log dosyalarını listeler
        /// </summary>
        public List<string> GetLogFiles()
        {
            if (Directory.Exists(_logsPath))
            {
                return Directory.GetFiles(_logsPath, "scan_*.txt")
                    .OrderByDescending(f => f)
                    .ToList();
            }
            return new List<string>();
        }
    }
}
