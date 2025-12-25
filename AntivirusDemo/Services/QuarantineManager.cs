/*
 * QuarantineManager.cs - Karantina Yönetim Servisi
 * 
 * Enfekte dosyaların karantinaya alınması, silinmesi ve geri yüklenmesi
 * işlemlerini yönetir. Karantina index'ini JSON dosyasında saklar.
 * 
 * Karantina Klasörü: %LocalAppData%\AV_Lab_Demo\Quarantine\
 */

using System.Text.Json;
using AntivirusDemo.Models;

namespace AntivirusDemo.Services
{
    /// <summary>
    /// Karantina yönetim servisi
    /// </summary>
    public class QuarantineManager
    {
        // Karantina klasörü yolu
        private readonly string _quarantinePath;
        
        // Karantina index dosyası yolu
        private readonly string _indexPath;
        
        // JSON serializer ayarları
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        /// <summary>
        /// Constructor - Karantina klasörünü ve index dosyasını hazırlar
        /// </summary>
        public QuarantineManager()
        {
            // Karantina klasörünü kullanıcı AppData altında oluştur
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _quarantinePath = Path.Combine(localAppData, "AV_Lab_Demo", "Quarantine");
            _indexPath = Path.Combine(_quarantinePath, "quarantine_index.json");

            // Klasörü oluştur
            EnsureQuarantineDirectory();
        }

        /// <summary>
        /// Karantina klasörünün var olduğundan emin olur
        /// </summary>
        private void EnsureQuarantineDirectory()
        {
            if (!Directory.Exists(_quarantinePath))
            {
                Directory.CreateDirectory(_quarantinePath);
            }
        }

        /// <summary>
        /// Karantina klasörü yolunu döndürür
        /// </summary>
        public string GetQuarantinePath() => _quarantinePath;

        /// <summary>
        /// Dosyayı karantinaya alır
        /// </summary>
        /// <param name="scanResult">Karantinaya alınacak dosyanın tarama sonucu</param>
        /// <returns>Karantina kaydı</returns>
        public QuarantineEntry QuarantineFile(ScanResult scanResult)
        {
            if (!File.Exists(scanResult.FilePath))
            {
                throw new FileNotFoundException("Dosya bulunamadı", scanResult.FilePath);
            }

            // Benzersiz isim oluştur (çakışmayı önlemek için)
            string uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(scanResult.FilePath)}.quarantine";
            string quarantineFilePath = Path.Combine(_quarantinePath, uniqueName);

            // Karantina kaydı oluştur
            var entry = new QuarantineEntry
            {
                Id = Guid.NewGuid().ToString(),
                OriginalPath = scanResult.FilePath,
                QuarantinePath = quarantineFilePath,
                FileHash = scanResult.FileHash,
                QuarantineDate = DateTime.Now,
                Reason = scanResult.Details,
                DetectionMethod = scanResult.MethodText,
                FileSize = scanResult.FileSize
            };

            // Dosyayı karantina klasörüne taşı
            File.Move(scanResult.FilePath, quarantineFilePath);

            // Index'e kaydet
            AddToIndex(entry);

            return entry;
        }

        /// <summary>
        /// Dosyayı karantinadan geri yükler
        /// </summary>
        /// <param name="entryId">Karantina kayıt ID'si</param>
        /// <returns>Başarılı olursa true</returns>
        public bool RestoreFile(string entryId)
        {
            var index = LoadIndex();
            var entry = index.Entries.FirstOrDefault(e => e.Id == entryId);

            if (entry == null)
            {
                throw new ArgumentException("Karantina kaydı bulunamadı", nameof(entryId));
            }

            if (!File.Exists(entry.QuarantinePath))
            {
                // Dosya karantina klasöründe yok, kaydı sil
                RemoveFromIndex(entryId);
                throw new FileNotFoundException("Karantina dosyası bulunamadı", entry.QuarantinePath);
            }

            // Orijinal klasörün var olduğundan emin ol
            string? originalDir = Path.GetDirectoryName(entry.OriginalPath);
            if (!string.IsNullOrEmpty(originalDir) && !Directory.Exists(originalDir))
            {
                Directory.CreateDirectory(originalDir);
            }

            // Orijinal dosya hala mevcutsa yeniden adlandır
            string restorePath = entry.OriginalPath;
            if (File.Exists(restorePath))
            {
                string dir = Path.GetDirectoryName(restorePath) ?? "";
                string name = Path.GetFileNameWithoutExtension(restorePath);
                string ext = Path.GetExtension(restorePath);
                restorePath = Path.Combine(dir, $"{name}_restored_{DateTime.Now:yyyyMMddHHmmss}{ext}");
            }

            // Dosyayı geri taşı
            File.Move(entry.QuarantinePath, restorePath);

            // Index'ten kaldır
            RemoveFromIndex(entryId);

            return true;
        }

        /// <summary>
        /// Karantinadaki dosyayı kalıcı olarak siler
        /// </summary>
        /// <param name="entryId">Karantina kayıt ID'si</param>
        /// <returns>Başarılı olursa true</returns>
        public bool DeleteFile(string entryId)
        {
            var index = LoadIndex();
            var entry = index.Entries.FirstOrDefault(e => e.Id == entryId);

            if (entry == null)
            {
                throw new ArgumentException("Karantina kaydı bulunamadı", nameof(entryId));
            }

            // Karantina dosyasını sil
            if (File.Exists(entry.QuarantinePath))
            {
                File.Delete(entry.QuarantinePath);
            }

            // Index'ten kaldır
            RemoveFromIndex(entryId);

            return true;
        }

        /// <summary>
        /// Tüm karantina kayıtlarını döndürür
        /// </summary>
        public List<QuarantineEntry> GetAllEntries()
        {
            var index = LoadIndex();
            return index.Entries;
        }

        /// <summary>
        /// Karantina sayısını döndürür
        /// </summary>
        public int GetQuarantineCount()
        {
            var index = LoadIndex();
            return index.Entries.Count;
        }

        /// <summary>
        /// Karantina index'ini dosyadan yükler
        /// </summary>
        private QuarantineIndex LoadIndex()
        {
            try
            {
                if (File.Exists(_indexPath))
                {
                    string json = File.ReadAllText(_indexPath);
                    var index = JsonSerializer.Deserialize<QuarantineIndex>(json);
                    return index ?? new QuarantineIndex();
                }
            }
            catch
            {
                // Hata durumunda boş index döndür
            }

            return new QuarantineIndex();
        }

        /// <summary>
        /// Karantina index'ini dosyaya kaydeder
        /// </summary>
        private void SaveIndex(QuarantineIndex index)
        {
            index.LastUpdated = DateTime.Now;
            string json = JsonSerializer.Serialize(index, _jsonOptions);
            File.WriteAllText(_indexPath, json);
        }

        /// <summary>
        /// Index'e kayıt ekler
        /// </summary>
        private void AddToIndex(QuarantineEntry entry)
        {
            var index = LoadIndex();
            index.Entries.Add(entry);
            SaveIndex(index);
        }

        /// <summary>
        /// Index'ten kayıt kaldırır
        /// </summary>
        private void RemoveFromIndex(string entryId)
        {
            var index = LoadIndex();
            index.Entries.RemoveAll(e => e.Id == entryId);
            SaveIndex(index);
        }

        /// <summary>
        /// Karantina klasörünü Windows Explorer'da açar
        /// </summary>
        public void OpenQuarantineFolder()
        {
            if (Directory.Exists(_quarantinePath))
            {
                System.Diagnostics.Process.Start("explorer.exe", _quarantinePath);
            }
        }
    }
}
