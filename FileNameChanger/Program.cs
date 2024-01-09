using System;
using System.IO;

class Program
{
    static void Main()
    {
        
        string folderPath = @"C:\Users\cosku\source\repos\CoskunGulcicek\CopiedSolution";

        Console.Write("Aranacak metni girin: ");
        string oldName = Console.ReadLine();

        Console.Write("Değiştirilecek metni girin: ");
        string newName = Console.ReadLine();

        ReplaceTextInFiles(folderPath, oldName, newName);

        Console.WriteLine("İşlem tamamlandı. Çıkış yapmak için bir tuşa basın.");
        Console.ReadKey();
    }

    static void ReplaceTextInFiles(string folderPath, string oldText, string newText)
    {
        try
        {
            // Klasördeki tüm dosya ve klasörleri listele
            string[] files = Directory.GetFiles(folderPath);
            string[] folders = Directory.GetDirectories(folderPath);

            // Dosyalardaki metinleri kontrol et ve değiştir
            foreach (string filePath in files)
            {
                ReplaceTextInFile(filePath, oldText, newText);
            }

            // Alt klasörleri kontrol et (recursive çağrı)
            foreach (string subFolder in folders)
            {
                ReplaceTextInFiles(subFolder, oldText, newText);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }

    static void ReplaceTextInFile(string filePath, string oldText, string newText)
    {
        try
        {
            // Dosya içeriğini oku
            string fileContent = File.ReadAllText(filePath);

            // Metni değiştir
            fileContent = fileContent.Replace(oldText, newText);

            // Dosyayı güncelle
            File.WriteAllText(filePath, fileContent);
            Console.WriteLine($"Dosya güncellendi: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }
}
