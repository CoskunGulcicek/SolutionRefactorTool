using System;
using System.IO;

class Program
{
    static void Main()
    {
        string sourceFolderPath = @"C:\Users\cosku\source\repos\CoskunGulcicek\BBSCrmSolution";
        string destinationFolderPath = @"C:\Users\cosku\source\repos\CoskunGulcicek\CopiedSolution";

        Console.WriteLine($"Kopyalama işlemi başlatılıyor... ({sourceFolderPath} => {destinationFolderPath})");

        try
        {
            // Klasörü kopyala
            CopyFolder(sourceFolderPath, destinationFolderPath);

            Console.WriteLine("Kopyalama işlemi tamamlandı.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }

        Console.WriteLine("İşlem tamamlandı. Çıkış yapmak için bir tuşa basın.");
        Console.ReadKey();
    }

    static void CopyFolder(string sourceFolder, string destinationFolder)
    {
        // Kaynak klasörü kontrol et
        if (!Directory.Exists(sourceFolder))
        {
            Console.WriteLine($"Hata: Kaynak klasör bulunamadı - {sourceFolder}");
            return;
        }

        // Hedef klasörü kontrol et veya oluştur
        if (!Directory.Exists(destinationFolder))
        {
            Directory.CreateDirectory(destinationFolder);
        }

        // Klasördeki tüm dosya ve klasörleri kopyala
        string[] files = Directory.GetFiles(sourceFolder);
        foreach (string file in files)
        {
            string fileName = Path.GetFileName(file);
            string destFilePath = Path.Combine(destinationFolder, fileName);
            File.Copy(file, destFilePath, true);
        }

        string[] subFolders = Directory.GetDirectories(sourceFolder);
        foreach (string subFolder in subFolders)
        {
            string folderName = Path.GetFileName(subFolder);
            string destFolderPath = Path.Combine(destinationFolder, folderName);

            // Alt klasörü kopyala (recursive)
            CopyFolder(subFolder, destFolderPath);
        }
    }
}
