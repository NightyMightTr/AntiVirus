using System;
using System.IO;
using System.Security.Cryptography;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        string[] virusDatabase = { "44d88612fea8a8f36de82e1278abb02f", "e59ff97941044f85df5297e1c302d260" };

        Console.Write("Taranacak klasör yolunu girin: ");
        string folderPath = Console.ReadLine() ?? "";

        if (Directory.Exists(folderPath))
        {
            string[] files = Directory.GetFiles(folderPath);
            foreach (var file in files)
            {
                try
                {
                    string fileHash = GetFileHash(file);
                    if (virusDatabase.Contains(fileHash))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[VİRÜS] {Path.GetFileName(file)} bulundu!");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[TEMİZ] {Path.GetFileName(file)}");
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"[HATA] {Path.GetFileName(file)} okunamadı: {ex.Message}");
                }
            }
        }
        else
        {
            Console.WriteLine("Geçersiz dizin!");
        }

        Console.ResetColor();
        Console.WriteLine("\nTarama tamamlandı. Çıkmak için bir tuşa basın.");
        Console.ReadKey();
    }

    static string GetFileHash(string filePath)
    {
        using (var md5 = MD5.Create())
        using (var stream = File.OpenRead(filePath))
        {
            var hash = md5.ComputeHash(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}