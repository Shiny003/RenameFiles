using System.Net;

namespace RenameFiles
{
    public class Program
    {
        static void Main()
        {
            var client = new WebClient();
            var downloaded = client.DownloadString(
                "https://raw.githubusercontent.com/dwyl/english-words/refs/heads/master/words_alpha.txt"
            );

            var list = downloaded
                .Split('\n')
                .Select(w => w.Trim())
                .Where(w => w.Length > 0)
                .ToList();

            Console.Write("Path: ");
            var path = Console.ReadLine();

            foreach (var file in Directory.GetFiles(path))
            {
                var ext = Path.GetExtension(file);
                var randomWord = list[Random.Shared.Next(list.Count)];
                var newFilePath = Path.Combine(path, randomWord + ext);

                RenameFile(file, newFilePath);
            }
        }

        static void RenameFile(string oldFilePath, string newFilePath)
        {
            try
            {
                File.Move(oldFilePath, newFilePath, false);
                Console.WriteLine($"Renamed: {Path.GetFileName(oldFilePath)} to {Path.GetFileName(newFilePath)}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error renaming '{Path.GetFileName(oldFilePath)}': {ex.Message}");
            }
        }
    }
}