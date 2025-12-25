/*
 * ScannerService.cs - Dosya Tarama Servisi
 * 
 * Dosyaları tarar ve tehdit tespiti yapar.
 * Üç farklı tespit yöntemi kullanır:
 * 1. Signature (İmza) - Bilinen pattern/marker arama
 * 2. Hash - Bilinen kötü amaçlı dosya hash'lerini karşılaştırma
 * 3. Heuristic (Sezgisel) - Davranış analizi
 */

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AntivirusDemo.Models;

namespace AntivirusDemo.Services
{
    /// <summary>
    /// İmza veritabanı yapısı (signatures.json)
    /// </summary>
    public class SignatureDatabase
    {
        /// <summary>Bilinen zararlı imzalar/pattern'ler</summary>
        public List<string> Signatures { get; set; } = new();
        
        /// <summary>Bilinen zararlı dosya hash'leri</summary>
        public List<string> KnownHashes { get; set; } = new();
    }

    /// <summary>
    /// Dosya tarama servisi - Ana tarama mantığını içerir
    /// </summary>
    public class ScannerService
    {
        // Demo için kullanılan varsayılan imza
        private const string DEFAULT_SIGNATURE = "INFECTED_MARKER: DEMO_EICAR_LIKE";
        
        // İmza veritabanı
        private SignatureDatabase _signatureDb;
        
        // Sezgisel analiz için sayaçlar
        private Dictionary<string, int> _markerCounts = new();
        private DateTime _lastResetTime = DateTime.Now;
        private const int HEURISTIC_THRESHOLD = 3; // Aynı marker 3+ kez bulunursa şüpheli

        /// <summary>
        /// Constructor - İmza veritabanını yükler
        /// </summary>
        public ScannerService()
        {
            _signatureDb = LoadSignatureDatabase();
        }

        /// <summary>
        /// İmza veritabanını dosyadan veya varsayılandan yükler
        /// </summary>
        private SignatureDatabase LoadSignatureDatabase()
        {
            string appPath = AppDomain.CurrentDomain.BaseDirectory;
            string sigPath = Path.Combine(appPath, "Data", "signatures.json");

            try
            {
                if (File.Exists(sigPath))
                {
                    string json = File.ReadAllText(sigPath);
                    var db = JsonSerializer.Deserialize<SignatureDatabase>(json);
                    return db ?? CreateDefaultDatabase();
                }
            }
            catch
            {
                // Hata durumunda varsayılan veritabanını kullan
            }

            return CreateDefaultDatabase();
        }

        /// <summary>
        /// Varsayılan imza veritabanı oluşturur
        /// </summary>
        private SignatureDatabase CreateDefaultDatabase()
        {
            return new SignatureDatabase
            {
                Signatures = new List<string>
                {
                    "INFECTED_MARKER: DEMO_EICAR_LIKE",
                    "DEMO-EICAR-LIKE-TEST-STRING"
                },
                KnownHashes = new List<string>()
            };
        }

        /// <summary>
        /// Tek bir dosyayı tarar
        /// </summary>
        /// <param name="filePath">Taranacak dosyanın yolu</param>
        /// <returns>Tarama sonucu</returns>
        public ScanResult ScanFile(string filePath)
        {
            var result = new ScanResult
            {
                FilePath = filePath,
                ScanDate = DateTime.Now
            };

            try
            {
                // Dosya bilgilerini al
                var fileInfo = new FileInfo(filePath);
                result.FileSize = fileInfo.Length;

                // Dosya içeriğini oku
                string content = File.ReadAllText(filePath, Encoding.UTF8);

                // Hash hesapla
                result.FileHash = CalculateSHA256(filePath);

                // 1. Hash-based detection (önce kontrol et - en kesin)
                if (CheckHashMatch(result.FileHash))
                {
                    result.Status = FileStatus.Infected;
                    result.Method = DetectionMethod.Hash;
                    result.Details = "Bilinen zararlı dosya hash'i eşleşti";
                    return result;
                }

                // 2. Signature-based detection
                string? matchedSignature = CheckSignatureMatch(content);
                if (matchedSignature != null)
                {
                    result.Status = FileStatus.Infected;
                    result.Method = DetectionMethod.Signature;
                    result.Details = $"İmza bulundu: {matchedSignature}";
                    
                    // Sezgisel analiz için sayacı güncelle
                    UpdateHeuristicCounter(matchedSignature);
                    
                    return result;
                }

                // 3. Heuristic detection (şüpheli davranış analizi)
                if (CheckHeuristicThreshold())
                {
                    // Aynı marker çok kısa sürede çok fazla dosyada bulundu
                    result.Status = FileStatus.Suspicious;
                    result.Method = DetectionMethod.Heuristic;
                    result.Details = "Şüpheli aktivite tespit edildi (çok sayıda benzer dosya)";
                    return result;
                }

                // Temiz dosya
                result.Status = FileStatus.Clean;
                result.Method = DetectionMethod.None;
                result.Details = "Tehdit bulunamadı";
            }
            catch (Exception ex)
            {
                // Dosya okunamadı - şüpheli olarak işaretle
                result.Status = FileStatus.Suspicious;
                result.Method = DetectionMethod.Heuristic;
                result.Details = $"Dosya okunamadı: {ex.Message}";
            }

            return result;
        }

        /// <summary>
        /// Klasörü asenkron olarak tarar
        /// </summary>
        /// <param name="folderPath">Taranacak klasör yolu</param>
        /// <param name="includeSubfolders">Alt klasörleri dahil et</param>
        /// <param name="progress">İlerleme raporu</param>
        /// <param name="cancellationToken">İptal token'ı</param>
        /// <returns>Tüm dosyaların tarama sonuçları</returns>
        public async Task<List<ScanResult>> ScanFolderAsync(
            string folderPath,
            bool includeSubfolders,
            IProgress<(int current, int total, string fileName)>? progress = null,
            CancellationToken cancellationToken = default)
        {
            var results = new List<ScanResult>();
            
            // Sezgisel sayaçları sıfırla (yeni tarama başlıyor)
            ResetHeuristicCounters();

            // Dosya listesini al
            var searchOption = includeSubfolders 
                ? SearchOption.AllDirectories 
                : SearchOption.TopDirectoryOnly;
            
            string[] files;
            try
            {
                files = Directory.GetFiles(folderPath, "*.*", searchOption);
            }
            catch (UnauthorizedAccessException)
            {
                // Erişim yetkisi yok
                return results;
            }

            int totalFiles = files.Length;
            int currentFile = 0;

            foreach (var file in files)
            {
                // İptal kontrolü
                cancellationToken.ThrowIfCancellationRequested();

                currentFile++;
                
                // İlerleme raporu
                progress?.Report((currentFile, totalFiles, Path.GetFileName(file)));

                // Dosyayı tara (async olarak)
                var result = await Task.Run(() => ScanFile(file), cancellationToken);
                results.Add(result);

                // UI'ın güncellenmesi için kısa bekleme
                await Task.Delay(10, cancellationToken);
            }

            return results;
        }

        /// <summary>
        /// SHA-256 hash hesaplar
        /// </summary>
        private string CalculateSHA256(string filePath)
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hashBytes = sha256.ComputeHash(stream);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
        }

        /// <summary>
        /// Hash eşleşmesi kontrol eder
        /// </summary>
        private bool CheckHashMatch(string fileHash)
        {
            return _signatureDb.KnownHashes
                .Any(h => h.Equals(fileHash, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// İmza eşleşmesi kontrol eder
        /// </summary>
        private string? CheckSignatureMatch(string content)
        {
            foreach (var signature in _signatureDb.Signatures)
            {
                if (content.Contains(signature, StringComparison.OrdinalIgnoreCase))
                {
                    return signature;
                }
            }
            return null;
        }

        /// <summary>
        /// Sezgisel analiz sayacını günceller
        /// </summary>
        private void UpdateHeuristicCounter(string signature)
        {
            // 1 dakikadan fazla geçtiyse sayaçları sıfırla
            if ((DateTime.Now - _lastResetTime).TotalMinutes > 1)
            {
                ResetHeuristicCounters();
            }

            if (_markerCounts.ContainsKey(signature))
            {
                _markerCounts[signature]++;
            }
            else
            {
                _markerCounts[signature] = 1;
            }
        }

        /// <summary>
        /// Sezgisel eşik kontrolü yapar
        /// </summary>
        private bool CheckHeuristicThreshold()
        {
            return _markerCounts.Values.Any(count => count >= HEURISTIC_THRESHOLD);
        }

        /// <summary>
        /// Sezgisel sayaçları sıfırlar
        /// </summary>
        private void ResetHeuristicCounters()
        {
            _markerCounts.Clear();
            _lastResetTime = DateTime.Now;
        }

        /// <summary>
        /// İmza veritabanına yeni hash ekler
        /// </summary>
        public void AddKnownHash(string hash)
        {
            if (!_signatureDb.KnownHashes.Contains(hash))
            {
                _signatureDb.KnownHashes.Add(hash);
            }
        }

        /// <summary>
        /// İmza sayısını döndürür
        /// </summary>
        public int GetSignatureCount() => _signatureDb.Signatures.Count;

        /// <summary>
        /// Bilinen hash sayısını döndürür
        /// </summary>
        public int GetKnownHashCount() => _signatureDb.KnownHashes.Count;
    }
}
