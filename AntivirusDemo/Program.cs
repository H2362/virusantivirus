/*
 * Program.cs - Uygulama Giriş Noktası
 * 
 * Windows Forms uygulamasının başlatıldığı ana dosya.
 */

namespace AntivirusDemo
{
    /// <summary>
    /// Uygulama başlatma sınıfı
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Windows Forms uygulama ayarları
            ApplicationConfiguration.Initialize();
            
            // Ana formu çalıştır
            Application.Run(new MainForm());
        }
    }
}
