using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Text File Statistics Analyzer ===\n");

        if (args.Length == 0)
        {
            Console.WriteLine("Usage: dotnet run <filepath>");
            Console.WriteLine("Example: dotnet run sample.txt");
            return;
        }

        string filePath = args[0];

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: File '{filePath}' not found.");
            return;
        }

        try
        {
            AnalyzeFile(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file: {ex.Message}");
        }
    }

    static void AnalyzeFile(string filePath)
    {
        // Read the entire file
        string content = File.ReadAllText(filePath);
        string[] lines = File.ReadAllLines(filePath);

        // Calculate statistics
        var stats = new TextStatistics
        {
            TotalCharacters = content.Length,
            CharactersWithoutSpaces = content.Count(c => !char.IsWhiteSpace(c)),
            TotalLines = lines.Length,
            NonEmptyLines = lines.Count(line => !string.IsNullOrWhiteSpace(line)),
            TotalWords = CountWords(content),
            TotalParagraphs = CountParagraphs(content),
            TotalSentences = CountSentences(content),
            AverageWordLength = CalculateAverageWordLength(content),
            LongestWord = FindLongestWord(content),
            MostCommonWords = GetMostCommonWords(content, 5)
        };

        // Display results
        DisplayStatistics(filePath, stats);
    }

    static int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return Regex.Matches(text, @"\b\w+\b").Count;
    }

    static int CountParagraphs(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        // Split by double newlines (paragraph breaks)
        var paragraphs = Regex.Split(text, @"(\r?\n\s*){2,}")
                              .Where(p => !string.IsNullOrWhiteSpace(p))
                              .ToArray();
        
        return Math.Max(1, paragraphs.Length);
    }

    static int CountSentences(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        // Count sentences based on terminal punctuation
        return Regex.Matches(text, @"[.!?]+").Count;
    }

    static double CalculateAverageWordLength(string text)
    {
        var words = Regex.Matches(text, @"\b\w+\b")
                        .Cast<Match>()
                        .Select(m => m.Value)
                        .ToList();

        if (words.Count == 0)
            return 0;

        return words.Average(w => w.Length);
    }

    static string FindLongestWord(string text)
    {
        var words = Regex.Matches(text, @"\b\w+\b")
                        .Cast<Match>()
                        .Select(m => m.Value)
                        .ToList();

        if (words.Count == 0)
            return "N/A";

        return words.OrderByDescending(w => w.Length).First();
    }

    static List<(string Word, int Count)> GetMostCommonWords(string text, int topCount)
    {
        var words = Regex.Matches(text.ToLower(), @"\b\w+\b")
                        .Cast<Match>()
                        .Select(m => m.Value)
                        .Where(w => w.Length > 3) // Filter out very short words
                        .ToList();

        if (words.Count == 0)
            return new List<(string, int)>();

        return words.GroupBy(w => w)
                   .OrderByDescending(g => g.Count())
                   .Take(topCount)
                   .Select(g => (g.Key, g.Count()))
                   .ToList();
    }

    static void DisplayStatistics(string filePath, TextStatistics stats)
    {
        Console.WriteLine($"File: {Path.GetFileName(filePath)}");
        Console.WriteLine($"Path: {Path.GetFullPath(filePath)}");
        Console.WriteLine(new string('-', 50));
        
        Console.WriteLine("\n📊 CHARACTER STATISTICS");
        Console.WriteLine($"  Total characters:          {stats.TotalCharacters:N0}");
        Console.WriteLine($"  Characters (no spaces):    {stats.CharactersWithoutSpaces:N0}");
        Console.WriteLine($"  Spaces:                    {stats.TotalCharacters - stats.CharactersWithoutSpaces:N0}");
        
        Console.WriteLine("\n📝 WORD STATISTICS");
        Console.WriteLine($"  Total words:               {stats.TotalWords:N0}");
        Console.WriteLine($"  Average word length:       {stats.AverageWordLength:F2} characters");
        Console.WriteLine($"  Longest word:              {stats.LongestWord}");
        
        Console.WriteLine("\n📄 STRUCTURE STATISTICS");
        Console.WriteLine($"  Total lines:               {stats.TotalLines:N0}");
        Console.WriteLine($"  Non-empty lines:           {stats.NonEmptyLines:N0}");
        Console.WriteLine($"  Paragraphs:                {stats.TotalParagraphs:N0}");
        Console.WriteLine($"  Sentences:                 {stats.TotalSentences:N0}");

        if (stats.MostCommonWords.Count > 0)
        {
            Console.WriteLine("\n🔤 MOST COMMON WORDS (>3 letters)");
            foreach (var (word, count) in stats.MostCommonWords)
            {
                Console.WriteLine($"  {word,-20} {count,5} times");
            }
        }

        Console.WriteLine("\n" + new string('-', 50));
        Console.WriteLine($"✅ Analysis complete!");
    }
}

class TextStatistics
{
    public int TotalCharacters { get; set; }
    public int CharactersWithoutSpaces { get; set; }
    public int TotalLines { get; set; }
    public int NonEmptyLines { get; set; }
    public int TotalWords { get; set; }
    public int TotalParagraphs { get; set; }
    public int TotalSentences { get; set; }
    public double AverageWordLength { get; set; }
    public string LongestWord { get; set; } = "";
    public List<(string Word, int Count)> MostCommonWords { get; set; } = new();
}
