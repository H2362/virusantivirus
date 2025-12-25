/*
 * VirusSimulator - Eğitim Amaçlı Zararsız Test Dosyası Üretici
 * 
 * AMAÇ:
 * Bu konsol uygulaması, antivirüs demo'sunu test etmek için zararsız dosyalar üretir.
 * Üretilen dosyalar GERÇEK malware DEĞİLDİR, sadece belirli text marker'lar içerir.
 * 
 * GÜVENLİK NOTU:
 * - Kendini kopyalamaz
 * - Sistem dosyalarına dokunmaz
 * - Registry/Startup işlemi yapmaz
 * - Process injection yapmaz
 * - Sadece kullanıcının belirlediği klasörde dosya üretir
 * 
 * Yazar: Eğitim Amaçlı Demo
 * Tarih: 2024
 */

using System;
using System.IO;
using System.Text;

namespace VirusSimulator
{
    /// <summary>
    /// Ana program sınıfı - Zararsız test dosyaları üretir
    /// </summary>
    class Program
    {
        // Antivirüs tarafından algılanacak demo marker
        // NOT: Bu GERÇEK bir malware imzası DEĞİLDİR!
        private const string INFECTED_MARKER = "INFECTED_MARKER: DEMO_EICAR_LIKE";
        
        // EICAR benzeri demo string (güvenli, zararsız)
        // Gerçek EICAR: X5O!P%@AP[4\PZX54(P^)7CC)7}$EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*
        // Bu sadece bir demo versiyonudur ve hiçbir antivirüs bunu gerçek tehdit olarak algılamaz
        private const string EICAR_DEMO = "DEMO-EICAR-LIKE-TEST-STRING-FOR-EDUCATIONAL-PURPOSE-ONLY";

        /// <summary>
        /// Uygulama giriş noktası
        /// </summary>
        static void Main(string[] args)
        {
            // Başlık ve açıklama göster
            PrintHeader();

            // Hedef klasörü al
            string targetFolder = GetTargetFolder();

            // Klasörü oluştur (yoksa)
            EnsureDirectoryExists(targetFolder);

            Console.WriteLine();
            Console.WriteLine("Dosyalar üretiliyor...");
            Console.WriteLine(new string('-', 60));

            // Temiz dosyalar üret
            CreateCleanFiles(targetFolder);

            // Infected dosyalar üret (zararsız demo marker'lar ile)
            CreateInfectedFiles(targetFolder);

            // EICAR benzeri demo dosya üret
            CreateEicarDemoFile(targetFolder);

            // Özet göster
            PrintSummary(targetFolder);

            Console.WriteLine();
            Console.WriteLine("Çıkmak için herhangi bir tuşa basın...");
            Console.ReadKey();
        }

        /// <summary>
        /// Uygulama başlığını gösterir
        /// </summary>
        static void PrintHeader()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          VirusSimulator - Eğitim Amaçlı Demo                 ║");
            Console.WriteLine("║          Zararsız Test Dosyası Üretici v1.0                  ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            // Güvenlik uyarısı
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ UYARI: Bu uygulama EĞİTİM AMAÇLIDIR!");
            Console.WriteLine("  Üretilen dosyalar GERÇEK malware değildir.");
            Console.WriteLine("  Sadece antivirüs demo'sunu test etmek için marker içerir.");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Kullanıcıdan hedef klasör yolunu alır
        /// </summary>
        static string GetTargetFolder()
        {
            // Varsayılan klasör: Kullanıcı Desktop altında AV_DEMO\infected_samples
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string defaultPath = Path.Combine(desktopPath, "AV_DEMO", "infected_samples");

            Console.WriteLine($"Varsayılan hedef klasör: {defaultPath}");
            Console.Write("Farklı bir klasör kullanmak için yolu girin (Enter = varsayılan): ");
            
            string? input = Console.ReadLine()?.Trim();
            
            // Kullanıcı Enter'a basarsa varsayılan klasörü kullan
            if (string.IsNullOrEmpty(input))
            {
                return defaultPath;
            }

            return input;
        }

        /// <summary>
        /// Klasörün var olduğundan emin olur, yoksa oluşturur
        /// </summary>
        static void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"✓ Klasör oluşturuldu: {path}");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"✓ Klasör mevcut: {path}");
            }
        }

        /// <summary>
        /// Temiz (zararsız, marker içermeyen) dosyalar üretir
        /// </summary>
        static void CreateCleanFiles(string targetFolder)
        {
            // clean_1.txt - Normal text dosyası
            string clean1Path = Path.Combine(targetFolder, "clean_1.txt");
            string clean1Content = @"Bu tamamen temiz bir dosyadır.
Lorem ipsum dolor sit amet, consectetur adipiscing elit.
Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.

Bu dosya hiçbir zararlı içerik barındırmaz.
Antivirüs taramasında 'Clean' olarak işaretlenmelidir.

Dosya Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.WriteAllText(clean1Path, clean1Content, Encoding.UTF8);
            PrintFileCreated(clean1Path, "Clean", ConsoleColor.Green);

            // clean_2.txt - Başka bir normal text dosyası
            string clean2Path = Path.Combine(targetFolder, "clean_2.txt");
            string clean2Content = @"Clean File #2 - Eğitim Amaçlı Demo

Bu dosya da tamamen zararsızdır.
İçeriği sadece normal text'tir.

1. Satır bir
2. Satır iki  
3. Satır üç

Güvenli içerik örneği.
Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.WriteAllText(clean2Path, clean2Content, Encoding.UTF8);
            PrintFileCreated(clean2Path, "Clean", ConsoleColor.Green);
        }

        /// <summary>
        /// Infected (demo marker içeren) dosyalar üretir
        /// NOT: Bu dosyalar GERÇEK zararlı yazılım DEĞİLDİR!
        /// </summary>
        static void CreateInfectedFiles(string targetFolder)
        {
            // infected_1.txt - Demo marker içeren dosya
            string infected1Path = Path.Combine(targetFolder, "infected_1.txt");
            string infected1Content = @"Bu dosya DEMO amaçlı infected marker içerir.
GERÇEK bir tehdit DEĞİLDİR!

" + INFECTED_MARKER + @"

Antivirüs bu marker'ı algılayarak dosyayı 'Infected' olarak işaretleyecek.
Bu tamamen eğitim amaçlıdır.

Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.WriteAllText(infected1Path, infected1Content, Encoding.UTF8);
            PrintFileCreated(infected1Path, "Infected (Demo)", ConsoleColor.Red);

            // infected_2.txt - Başka bir demo marker içeren dosya
            string infected2Path = Path.Combine(targetFolder, "infected_2.txt");
            string infected2Content = @"Infected Demo File #2

Bu da eğitim amaçlı bir test dosyasıdır.
Zararsız demo marker içerir:

" + INFECTED_MARKER + @"

Hash-based ve Signature-based detection test için kullanılır.

Oluşturulma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.WriteAllText(infected2Path, infected2Content, Encoding.UTF8);
            PrintFileCreated(infected2Path, "Infected (Demo)", ConsoleColor.Red);
        }

        /// <summary>
        /// EICAR benzeri demo test dosyası üretir
        /// NOT: Bu GERÇEK EICAR test string'i DEĞİLDİR, zararsız bir demo versiyonudur
        /// </summary>
        static void CreateEicarDemoFile(string targetFolder)
        {
            string eicarPath = Path.Combine(targetFolder, "eicar_demo.txt");
            string eicarContent = @"EICAR-Benzeri Demo Test Dosyası
================================

NOT: Bu dosya GERÇEK EICAR test string'i içermez!
Sadece eğitim amaçlı bir demo marker içerir.

Demo String:
" + EICAR_DEMO + @"

Infected Marker:
" + INFECTED_MARKER + @"

AÇIKLAMA:
- Gerçek EICAR test string'i bazı antivirüsler tarafından algılanabilir
- Bu demo versiyonu sadece eğitim amaçlıdır
- Hiçbir antivirüs yazılımı bunu gerçek tehdit olarak algılamaz

Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

            File.WriteAllText(eicarPath, eicarContent, Encoding.UTF8);
            PrintFileCreated(eicarPath, "EICAR Demo", ConsoleColor.Magenta);
        }

        /// <summary>
        /// Dosya oluşturulduğunda bilgi mesajı yazdırır
        /// </summary>
        static void PrintFileCreated(string filePath, string type, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write($"  [{type}] ");
            Console.ResetColor();
            Console.WriteLine(Path.GetFileName(filePath));
        }

        /// <summary>
        /// Özet bilgi gösterir
        /// </summary>
        static void PrintSummary(string targetFolder)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 60));
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("ÖZET:");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine($"Hedef Klasör: {targetFolder}");
            Console.WriteLine();
            
            // Oluşturulan dosyaları listele
            if (Directory.Exists(targetFolder))
            {
                var files = Directory.GetFiles(targetFolder);
                Console.WriteLine($"Toplam {files.Length} dosya üretildi:");
                Console.WriteLine();

                foreach (var file in files)
                {
                    var info = new FileInfo(file);
                    string status = File.ReadAllText(file).Contains(INFECTED_MARKER) 
                        ? "[INFECTED]" 
                        : "[CLEAN]   ";
                    
                    Console.ForegroundColor = status.Contains("INFECTED") ? ConsoleColor.Red : ConsoleColor.Green;
                    Console.Write($"  {status} ");
                    Console.ResetColor();
                    Console.WriteLine($"{info.Name,-25} ({info.Length} bytes)");
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("SONRAKİ ADIM:");
            Console.WriteLine("AntivirusDemo uygulamasını çalıştırın ve bu klasörü taratın.");
            Console.ResetColor();
        }
    }
}
