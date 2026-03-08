using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class TestAna {
    static void Main() {
        var dictFile = @"C:\Users\psych\Documents\programming\ShadowLark\ShadowLarkMythos\Resources\words_large.txt";
        var lines = File.ReadAllLines(dictFile)
            .Select(w => w.Trim().ToLowerInvariant())
            .Where(w => w.Length >= 3 && w.All(char.IsLetter))
            .Distinct()
            .ToList();
            
        var shorts = new[] { "a", "i", "an", "as", "at", "be", "by", "do", "go", "he",
                              "in", "is", "it", "me", "my", "no", "of", "on", "or",
                              "so", "to", "up", "us", "we" };
        lines.AddRange(shorts);
        var coreRoots = new[] { "hawk", "owl", "star", "sun", "moon", "word", "hand", "mind", "soul", "earth", "fire", "water", "wind", "dark", "light", "shadow", "lord", "king", "queen", "gold", "silver", "lead", "iron", "stone", "tree", "river", "path", "door", "gate", "key", "dorsal", "ash" };
        foreach(var root in coreRoots) {
            if (!lines.Contains(root)) lines.Add(root);
        }
        lines = lines.Distinct().ToList();
        
        var targetCounts = GetLetterCounts("shadowlark");

        var validWords = lines
            .Where(w => CanForm(GetLetterCounts(w), targetCounts))
            .OrderByDescending(w => w.Length)
            .ToList();

        Console.WriteLine($"Valid words: {validWords.Count}");
        Console.WriteLine($"Contains dorsal: {validWords.Contains("dorsal")}");
        Console.WriteLine($"Contains hawk: {validWords.Contains("hawk")}");
        Console.WriteLine($"Contains shadow: {validWords.Contains("shadow")}");
        Console.WriteLine($"Contains lark: {validWords.Contains("lark")}");
        
        var results = new List<string>();
        var currentCombo = new List<string>();
        int iterations = 0;

        void Search(int startIndex, int[] currentCounts)
        {
            iterations++;
            if (results.Count >= 3000 || iterations > 300000) return;

            if (IsPerfectMatch(currentCounts, targetCounts))
            {
                string resultStr = string.Join(" ", currentCombo.OrderBy(w => w));
                if (!results.Contains(resultStr)) {
                    results.Add(resultStr);
                    if (resultStr.Contains("hawk") || resultStr.Contains("lark")) {
                        Console.WriteLine($"FOUND FAST: {resultStr} at iteration {iterations}");
                    }
                }
                return;
            }

            for (int i = startIndex; i < validWords.Count; i++)
            {
                if (results.Count >= 3000 || iterations > 300000) return;
                var wordCounts = GetLetterCounts(validWords[i]);
                if (CanAdd(wordCounts, currentCounts, targetCounts))
                {
                    AddCounts(currentCounts, wordCounts);
                    currentCombo.Add(validWords[i]);
                    Search(i, currentCounts);
                    currentCombo.RemoveAt(currentCombo.Count - 1);
                    SubtractCounts(currentCounts, wordCounts);
                }
            }
        }

        Search(0, new int[26]);
        Console.WriteLine($"Iterations run: {iterations}, Total Results: {results.Count}");
        
        Console.WriteLine("Top 10:");
        foreach (var r in results.OrderBy(s => s.Count(c => c == ' ')).ThenBy(s => s).Take(10)) {
            Console.WriteLine(r);
        }
    }
    
    static int[] GetLetterCounts(string s) {
        int[] c = new int[26];
        foreach (char ch in s) if (ch >= 'a' && ch <= 'z') c[ch - 'a']++;
        return c;
    }
    static bool CanForm(int[] w, int[] t) {
        for (int i = 0; i < 26; i++) if (w[i] > t[i]) return false;
        return true;
    }
    static bool CanAdd(int[] w, int[] c, int[] t) {
        for (int i = 0; i < 26; i++) if (c[i] + w[i] > t[i]) return false;
        return true;
    }
    static void AddCounts(int[] c, int[] w) { for (int i = 0; i < 26; i++) c[i] += w[i]; }
    static void SubtractCounts(int[] c, int[] w) { for (int i = 0; i < 26; i++) c[i] -= w[i]; }
    static bool IsPerfectMatch(int[] c, int[] t) {
        for (int i = 0; i < 26; i++) if (c[i] != t[i]) return false;
        return true;
    }
}
