using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        string folderPath = @"C:\Users\cosku\source\repos\CoskunGulcicek\CopiedSolution";

        Console.Write("Aranacak metni girin: ");
        string oldName = Console.ReadLine();

        Console.Write("Değiştirilecek metni girin: ");
        string newName = Console.ReadLine();

        string[] allowedExtensions = { ".cs", ".cshtml", ".asax", ".ps1", ".ts", ".csproj", ".sln", ".xaml", ".json", ".js", ".xml", ".config" };

        ReplaceNamesInFilesAndFolders(folderPath, oldName, newName, allowedExtensions);

        Console.WriteLine("İşlem tamamlandı. Çıkış yapmak için bir tuşa basın.");
        Console.ReadKey();
    }

    static void ReplaceNamesInFilesAndFolders(string folderPath, string oldName, string newName, string[] allowedExtensions)
    {
        try
        {
            // Klasördeki tüm dosya ve klasörleri listele
            string[] files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(file => allowedExtensions.Any(ext => file.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                .ToArray();

            // Dosya ve klasör isimlerindeki metinleri kontrol et ve değiştir
            foreach (string filePath in files)
            {
                ReplaceNameInFileOrFolder(filePath, oldName, newName);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }

    static void ReplaceNameInFileOrFolder(string path, string oldName, string newName)
    {
        try
        {
            string directoryName = Path.GetDirectoryName(path);
            string fileName = Path.GetFileName(path);

            // Klasör veya dosya adında metin varsa değiştir
            if (directoryName.Contains(oldName))
            {
                string newDirectoryName = directoryName.Replace(oldName, newName);
                Directory.Move(directoryName, newDirectoryName);
                Console.WriteLine($"Klasör adı güncellendi: {directoryName} => {newDirectoryName}");
            }

            if (fileName.Contains(oldName))
            {
                string newFileName = fileName.Replace(oldName, newName);
                string newPath = Path.Combine(directoryName, newFileName);
                File.Move(path, newPath);
                Console.WriteLine($"Dosya adı güncellendi: {path} => {newPath}");
            }

            // .csproj dosyasının içeriğini kontrol et ve değiştir
            if (Path.GetExtension(path).Equals(".csproj", StringComparison.OrdinalIgnoreCase))
            {
                string fileContent = File.ReadAllText(path);
                if (fileContent.Contains(oldName))
                {
                    string newFileContent = fileContent.Replace(oldName, newName);
                    File.WriteAllText(path, newFileContent);
                    Console.WriteLine($".csproj dosya içeriği güncellendi: {path}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }
}
