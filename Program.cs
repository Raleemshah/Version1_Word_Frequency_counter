using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        // --- Get directory path from user ---
        string directoryPath;

        if (args.Length > 0)
        {
            directoryPath = args[0];
        }
        else
        {
            Console.Write("Enter the directory path containing .txt files: ");
            directoryPath = Console.ReadLine()?.Trim() ?? "";
        }

        // --- Validate directory ---
        if (!Directory.Exists(directoryPath))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: Directory not found -> {directoryPath}");
            Console.ResetColor();
            return;
        }

        // --- Find all .txt files ---
        string[] txtFiles = Directory.GetFiles(directoryPath, "*.txt");

        if (txtFiles.Length == 0)
        {
            Console.WriteLine("No .txt files found in the specified directory.");
            return;
        }

        Console.WriteLine($"\nFound {txtFiles.Length} .txt file(s) in: {directoryPath}\n");

        // --- Count word frequencies across all files ---
        var wordFrequency = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (string filePath in txtFiles)
        {
            string fileName = Path.GetFileName(filePath);
            Console.WriteLine($"  Reading: {fileName}");

            string content = File.ReadAllText(filePath);

            // Split into words: keep only letters and digits
            string[] words = Regex.Split(content, @"[^a-zA-Z0-9]+")
                                  .Where(w => !string.IsNullOrWhiteSpace(w))
                                  .ToArray();

            foreach (string word in words)
            {
                string lower = word.ToLower();
                if (wordFrequency.ContainsKey(lower))
                    wordFrequency[lower]++;
                else
                    wordFrequency[lower] = 1;
            }
        }

        // --- Display results sorted by frequency (highest first) ---
        Console.WriteLine("\n" + new string('=', 40));
        Console.WriteLine($"{"WORD",-20} {"FREQUENCY",10}");
        Console.WriteLine(new string('=', 40));

        var sorted = wordFrequency
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key);

        foreach (var kv in sorted)
        {
            Console.WriteLine($"{kv.Key,-20} {kv.Value,10}");
        }

        Console.WriteLine(new string('=', 40));
        Console.WriteLine($"\nTotal unique words: {wordFrequency.Count}");
        Console.WriteLine($"Total words counted: {wordFrequency.Values.Sum()}");
    }
}
