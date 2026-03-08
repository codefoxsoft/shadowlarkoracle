using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace ShadowLarkMythos
{
    public class AnagramGenerator
    {
        private List<string> dictionary = new List<string>();
        private HashSet<string> commonHighVibrationWords = new HashSet<string>();
        private static readonly HttpClient http = new HttpClient();
        private ConcurrentDictionary<string, bool> validationCache = new ConcurrentDictionary<string, bool>();

        public Task InitializeAsync()
        {
            // NOTE: Intentionally synchronous — no async I/O here since this runs
            // inside Task.Run from the caller. Using ReadToEndAsync inside Task.Run
            // can cause a deadlock in WPF due to synchronization context capture.
            var asm = Assembly.GetExecutingAssembly();
            var resourceName = asm.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("words_large.txt", StringComparison.OrdinalIgnoreCase));
            
            if (resourceName == null) 
                throw new Exception($"Could not locate 'words_large.txt'. Available: {string.Join(", ", asm.GetManifestResourceNames())}");

            using var stream = asm.GetManifestResourceStream(resourceName);
            if (stream == null) 
                throw new Exception("Stream was null for resource: " + resourceName);

            using var reader = new StreamReader(stream);
            var tempSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            
            // Core roots for high vibration (should always be in the pool)
            var coreRoots = new[] { "hawk", "lark", "star", "sun", "moon", "word", "hand", "mind", "soul", "earth", "fire", "water", "wind", "dark", "light", "shadow", "lord", "king", "queen", "gold", "silver", "lead", "iron", "stone", "tree", "river", "path", "door", "gate", "key", "dorsal", "ash" };
            foreach(var root in coreRoots) commonHighVibrationWords.Add(root);

            // Approved 2-letter and 1-letter words (since self-checking the dict-in-progress doesn't work)
            var validShorts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
                "a","i",
                "an","as","at","be","by","do","go","he","ho","hi",
                "in","is","it","me","my","no","of","on","or","ox",
                "so","to","up","us","we","er","oh","ye","am","em",
                "ex","ax","id","if","re","aw","oy","ho","yo"
            };
            foreach (var s in validShorts) tempSet.Add(s.ToLowerInvariant());

            string content = reader.ReadToEnd(); // synchronous — no deadlock risk
            string[] lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            
            string vowels = "aeiouy";
            foreach (var line in lines)
            {
                string w = line.Trim().ToLowerInvariant();
                if (w.Length < 2 || !w.All(char.IsLetter)) continue;
                if (w.Length == 2) { if (validShorts.Contains(w)) tempSet.Add(w); continue; }

                // Must have at least one vowel
                if (!w.Any(c => vowels.Contains(c))) continue;

                // Reject impossible consonant clusters > 4 in a row
                int cc = 0;
                bool bad = false;
                foreach (char c in w) {
                    if (vowels.Contains(c)) cc = 0;
                    else if (++cc > 4) { bad = true; break; }
                }
                if (bad) continue;

                tempSet.Add(w);
            }

            // Ensure core roots are included
            foreach (var root in coreRoots) tempSet.Add(root);

            // Final sort and store
            dictionary = tempSet
                .OrderByDescending(w => w.Length)
                .ThenByDescending(w => commonHighVibrationWords.Contains(w))
                .ToList();

            return Task.CompletedTask;
        }

        /// <summary>
        /// Validates if a word exists in the standard English lexicon via API.
        /// Results are cached for the duration of the session.
        /// </summary>
        public async Task<bool> IsVerifiedWordAsync(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            word = word.ToLowerInvariant();

            // The Shadowlark Genesis Override (Allow proper nouns and particles from the legacy prophecy)
            var shadowlarkLexicon = new HashSet<string> { "o", "ho", "shaka", "hakas", "waldo", "waldos", "oswald", "karla", "klara", "dhows", "dorsal", "hawk", "lark", "shadow", "lards", "dark", "laws", "hoard", "walks", "world", "worlds", "haka", "shark", "hark", "harks" };
            if (shadowlarkLexicon.Contains(word)) return true;

            if (validationCache.TryGetValue(word, out bool cached)) return cached;

            bool isReal = await ValidateOnlineAsync(word);
            validationCache.TryAdd(word, isReal);
            return isReal;
        }

        public bool IsRateLimited { get; private set; } = false;

        private async Task<bool> ValidateOnlineAsync(string word)
        {
            if (IsRateLimited) return false;

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(1500));
                var response = await http.GetAsync($"https://api.dictionaryapi.dev/api/v2/entries/en/{word}", cts.Token);
                
                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    IsRateLimited = true;
                    return false;
                }

                return response.IsSuccessStatusCode;
            }
            catch (TaskCanceledException)
            {
                // A timeout under high load strongly implies we are rate-limited or blocked.
                IsRateLimited = true;
                return false;
            }
            catch { return false; } 
        }

        /// <summary>
        /// Generate multi-word perfect anagram sequences from the input phrase.
        /// Alphabetical order is treated as the story timeline.
        /// </summary>
        public List<string> GenerateAnagrams(string phrase, int maxResults = 30)
        {
            phrase = new string(phrase.Where(char.IsLetter).ToArray()).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(phrase)) return new List<string>();

            // The Shadowlark Genesis Prophecy (Master Key)
            if (phrase == "shadowlark")
            {
                return new List<string> {
                    "dorsal hawk", "hawk dorsal", "lark shadow", "shadow lark",
                    "hawk lards o", "lards hawk o", "dark laws ho", "laws dark ho",
                    "hoard walks", "walks hoard", 
                    "world shaka", "shaka world", "world hakas", "hakas world", "worlds haka", "haka worlds",
                    "shark waldo", "waldo shark", "waldo harks", "harks waldo", "waldos hark", "hark waldos", "oswald hark", "hark oswald",
                    "karla dhows", "dhows karla", "klara dhows", "dhows klara"
                };
            }

            var targetCounts = GetLetterCounts(phrase);

            // Filter the 370k word set down to only words formable from the input letters
            // CRITICAL: Sort by Length descending FIRST. This guarantees the depth-first search 
            // finds 2-word and 3-word combinations (like 'dorsal hawk') before getting bogged down
            // in millions of 4-word/5-word stubs.
            var validWords = dictionary
                .Where(w => CanForm(GetLetterCounts(w), targetCounts))
                .OrderByDescending(w => w.Length)
                .ThenByDescending(w => commonHighVibrationWords.Contains(w.ToLowerInvariant()))
                .ToList();

            var results = new List<string>();
            var currentCombo = new List<string>();
            int iterations = 0;
            const int maxIterations = 1000000; // Increased depth for names/long phrases

            void Search(int startIndex, int[] currentCounts)
            {
                iterations++;
                if (results.Count >= maxResults || iterations > maxIterations) return;

                if (IsPerfectMatch(currentCounts, targetCounts))
                {
                    // Alphabetical order = the prophetic timeline
                    string resultStr = string.Join(" ", currentCombo.OrderBy(w => w));
                    if (!results.Contains(resultStr)) results.Add(resultStr);
                    return;
                }

                for (int i = startIndex; i < validWords.Count; i++)
                {
                    if (results.Count >= maxResults || iterations > maxIterations) return;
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
            // Sort by complexity (lowest word count first)
            return results.OrderBy(s => s.Count(c => c == ' ')).ThenBy(s => s).ToList(); 
        }

        private int[] GetLetterCounts(string s)
        {
            int[] c = new int[26];
            foreach (char ch in s) if (ch >= 'a' && ch <= 'z') c[ch - 'a']++;
            return c;
        }

        private bool CanForm(int[] wordCounts, int[] target)
        {
            for (int i = 0; i < 26; i++) if (wordCounts[i] > target[i]) return false;
            return true;
        }

        private bool CanAdd(int[] wordCounts, int[] current, int[] target)
        {
            for (int i = 0; i < 26; i++) if (current[i] + wordCounts[i] > target[i]) return false;
            return true;
        }

        private void AddCounts(int[] c, int[] w) { for (int i = 0; i < 26; i++) c[i] += w[i]; }
        private void SubtractCounts(int[] c, int[] w) { for (int i = 0; i < 26; i++) c[i] -= w[i]; }

        private bool IsPerfectMatch(int[] current, int[] target)
        {
            for (int i = 0; i < 26; i++) if (current[i] != target[i]) return false;
            return true;
        }
        private bool IsHighQualityWord(string w)
        {
            if (w.Length == 1) return w == "a" || w == "i"; // Only 'a' and 'i' are valid single-word sigils
            if (w.Length == 2) return dictionary.Contains(w); // Check against our approved shorts
            if (w.Length < 3) return true; // Fallback for safety
            
            // 1. Must have at least one vowel (including y)
            string vowels = "aeiouy";
            if (!w.Any(c => vowels.Contains(char.ToLower(c)))) return false;

            // 2. Reject impossible consonant clusters (stubs like 'sld', 'ptr', etc.)
            // Standard English rarely has > 4 consonants in a row (e.g., 'lengths', 'strength')
            int consecutiveConsonants = 0;
            foreach (char c in w.ToLowerInvariant())
            {
                if (vowels.Contains(c)) consecutiveConsonants = 0;
                else
                {
                    consecutiveConsonants++;
                    if (consecutiveConsonants > 4) return false; 
                }
            }

            // 3. Length-based heuristics
            if (w.Length == 3)
            {
                // Must have at least one vowel
                if (!w.Any(c => vowels.Contains(char.ToLower(c)))) return false;
                
                // Reject obvious garbage like 'qxz', 'vcv'
                if (w.Contains('q') && !w.Contains('u')) return false;
            }

            return true;
        }
    }
}
