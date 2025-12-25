/*
 * ScanResult.cs - Tarama Sonuç Modeli
 * 
 * Her dosyanın tarama sonucunu temsil eder.
 * Dosya yolu, durumu, tespit yöntemi ve detayları içerir.
 */

namespace AntivirusDemo.Models
{
    /// <summary>
    /// Dosya durumu enum'u
    /// </summary>
    public enum FileStatus
    {
        /// <summary>Temiz - Hiçbir tehdit tespit edilmedi</summary>
        Clean,
        
        /// <summary>Şüpheli - Potansiyel tehdit, ancak kesin değil</summary>
        Suspicious,
        
        /// <summary>Enfekte - Kesin tehdit tespit edildi</summary>
        Infected
    }

    /// <summary>
    /// Tespit yöntemi enum'u
    /// </summary>
    public enum DetectionMethod
    {
        /// <summary>Tespit yok</summary>
        None,
        
        /// <summary>İmza tabanlı tespit - Bilinen pattern/marker bulundu</summary>
        Signature,
        
        /// <summary>Hash tabanlı tespit - Bilinen kötü amaçlı dosya hash'i eşleşti</summary>
        Hash,
        
        /// <summary>Sezgisel tespit - Davranış analizi ile şüpheli bulundu</summary>
        Heuristic
    }

    /// <summary>
    /// Tek bir dosyanın tarama sonucunu temsil eden sınıf
    /// </summary>
    public class ScanResult
    {
        /// <summary>
        /// Taranan dosyanın tam yolu
        /// </summary>
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Sadece dosya adı (görüntüleme için)
        /// </summary>
        public string FileName => Path.GetFileName(FilePath);

        /// <summary>
        /// Dosyanın durumu (Clean/Suspicious/Infected)
        /// </summary>
        public FileStatus Status { get; set; } = FileStatus.Clean;

        /// <summary>
        /// Durum string olarak (DataGrid için)
        /// </summary>
        public string StatusText => Status switch
        {
            FileStatus.Clean => "✓ Temiz",
            FileStatus.Suspicious => "⚠ Şüpheli",
            FileStatus.Infected => "✗ Enfekte",
            _ => "Bilinmiyor"
        };

        /// <summary>
        /// Tespit yöntemi (None/Signature/Hash/Heuristic)
        /// </summary>
        public DetectionMethod Method { get; set; } = DetectionMethod.None;

        /// <summary>
        /// Tespit yöntemi string olarak (DataGrid için)
        /// </summary>
        public string MethodText => Method switch
        {
            DetectionMethod.None => "-",
            DetectionMethod.Signature => "İmza",
            DetectionMethod.Hash => "Hash",
            DetectionMethod.Heuristic => "Sezgisel",
            _ => "Bilinmiyor"
        };

        /// <summary>
        /// Ek detaylar (bulunan imza, eşleşen hash vb.)
        /// </summary>
        public string Details { get; set; } = string.Empty;

        /// <summary>
        /// Dosyanın SHA-256 hash değeri
        /// </summary>
        public string FileHash { get; set; } = string.Empty;

        /// <summary>
        /// Dosya boyutu (bytes)
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// Tarama tarihi
        /// </summary>
        public DateTime ScanDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Dosyanın karantinaya alınıp alınmadığı
        /// </summary>
        public bool IsQuarantined { get; set; } = false;

        /// <summary>
        /// Sonuç özeti (log için)
        /// </summary>
        public override string ToString()
        {
            return $"[{Status}] {FileName} - {Method}: {Details}";
        }
    }
}
