/*
 * QuarantineEntry.cs - Karantina Kayıt Modeli
 * 
 * Karantinaya alınan her dosyanın bilgilerini saklar.
 * Orijinal yol, karantina yolu, hash ve tarih bilgilerini içerir.
 */

namespace AntivirusDemo.Models
{
    /// <summary>
    /// Karantinaya alınmış bir dosyanın kaydını temsil eden sınıf
    /// </summary>
    public class QuarantineEntry
    {
        /// <summary>
        /// Benzersiz kayıt ID'si
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Dosyanın orijinal (eski) tam yolu
        /// </summary>
        public string OriginalPath { get; set; } = string.Empty;

        /// <summary>
        /// Dosyanın orijinal adı
        /// </summary>
        public string OriginalFileName => Path.GetFileName(OriginalPath);

        /// <summary>
        /// Dosyanın karantina klasöründeki yolu
        /// </summary>
        public string QuarantinePath { get; set; } = string.Empty;

        /// <summary>
        /// Dosyanın SHA-256 hash değeri
        /// </summary>
        public string FileHash { get; set; } = string.Empty;

        /// <summary>
        /// Karantinaya alınma tarihi
        /// </summary>
        public DateTime QuarantineDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Karantinaya alınma tarihi (formatlanmış)
        /// </summary>
        public string QuarantineDateText => QuarantineDate.ToString("dd.MM.yyyy HH:mm:ss");

        /// <summary>
        /// Karantinaya alınma sebebi
        /// </summary>
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Tespit yöntemi
        /// </summary>
        public string DetectionMethod { get; set; } = string.Empty;

        /// <summary>
        /// Dosya boyutu (bytes)
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// Dosya boyutu (formatlanmış)
        /// </summary>
        public string FileSizeText
        {
            get
            {
                if (FileSize < 1024)
                    return $"{FileSize} B";
                else if (FileSize < 1024 * 1024)
                    return $"{FileSize / 1024.0:F1} KB";
                else
                    return $"{FileSize / (1024.0 * 1024.0):F1} MB";
            }
        }

        /// <summary>
        /// Özet bilgi
        /// </summary>
        public override string ToString()
        {
            return $"[{QuarantineDateText}] {OriginalFileName} - {Reason}";
        }
    }

    /// <summary>
    /// Karantina index dosyasının yapısı
    /// </summary>
    public class QuarantineIndex
    {
        /// <summary>
        /// Karantina kayıtları listesi
        /// </summary>
        public List<QuarantineEntry> Entries { get; set; } = new List<QuarantineEntry>();

        /// <summary>
        /// Son güncelleme tarihi
        /// </summary>
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
