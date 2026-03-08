using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ShadowLarkMythos
{
    // ═══════════════════════════════════════════════════════════════════════════
    //  WORD TRANSLATOR — Direct Anagram Glossary With Sacred Annotations
    // ═══════════════════════════════════════════════════════════════════════════
    //
    //  For each line from the left anagram panel (e.g. "hark wolds"), this
    //  translator produces a direct "what these words MEAN" glossary entry.
    //  
    //  It uses the Free Dictionary API (https://dictionaryapi.dev/) as a first
    //  source of definitions. If offline or the word fails, it falls back to
    //  the Pythagorean / elemental sacred meaning to give *some* translation.
    //
    //  Each word entry shows:
    //    - The word in caps
    //    - Dictionary definition (1 sentence)
    //    - Part of speech
    //    - Pythagorean root → Element → Planet
    //    - A one-line sacred/narrative fragment tying it to the sequence
    //
    // ═══════════════════════════════════════════════════════════════════════════
    public static class WordTranslator
    {
        private static readonly HttpClient http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(3) // fast timeout to stay responsive offline
        };

        /// <summary>
        /// Translates a full anagram line (space-separated words) into a
        /// direct glossary entry. Each word is defined and annotated.
        /// </summary>
        public static async Task<TranslationItem> TranslateLineAsync(int index, string anagramLine)
        {
            string[] words = anagramLine.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var item = new TranslationItem
            {
                Header = $"{index,2}. {anagramLine.ToUpper()}"
            };

            foreach (var word in words)
            {
                var analysis = NumerologyEngine.AnalyzeWord(word);
                var (definition, synonyms) = await FetchDefinitionAndSynonymsAsync(word);

                var entry = new WordEntry
                {
                    WordHead = $"{word.ToUpper()} [{analysis.ElementalTone} · {analysis.Letters.FirstOrDefault()?.Planet ?? "?"}]",
                    Definition = definition,
                    Symbology = $"Root {analysis.PythagoreanRoot} ({analysis.NarrativeTone}) · Geometry: {analysis.SacredGeomNote}"
                };

                // Add synonyms if available to the definition string for compactness
                if (!string.IsNullOrWhiteSpace(synonyms))
                    entry.Definition += $" (Synonyms: {synonyms})";

                item.WordEntries.Add(entry);
            }

            item.Footer = $"── {BuildGroupFragment(words)}";
            return item;
        }

        private static string BuildGroupFragment(string[] words)
        {
            // The group fragment weaves the dominant elements of the words into
            // a single poetic line describing what the combination "does" narratively.
            var analyses = words.Select(NumerologyEngine.AnalyzeWord).ToList();
            if (analyses.Count == 0) return "Void vibration";
            
            // Safe split handling for elements like "🌀 Void" (no space)
            string elements = string.Join(" + ", analyses
                .Select(a => a.ElementalTone.Contains(' ') ? a.ElementalTone.Split(' ')[1] : a.ElementalTone)
                .Distinct());
                
            int combinedRoot = NumerologyEngine.Reduce(analyses.Sum(a => a.PythagoreanRoot));
            string tone = NumerologyEngine.GetNarrativeTone(combinedRoot);

            return $"Combined vibration [{elements}] → {tone}";
        }

        /// <summary>
        /// Fetches the first definition and synonyms of a word from multiple sources.
        /// Cascade: Free Dictionary API → Built-in Esoteric Lexicon → Sacred Fallback
        /// </summary>
        private static async Task<(string definition, string synonyms)> FetchDefinitionAndSynonymsAsync(string word)
        {
            word = word.ToLowerInvariant().Trim();

            // 0. Always try built-in lexicon first for known esoteric/rare/short words
            //    This includes Greek letters, Latin roots, nautical, archaic English
            if (BuiltInLexicon.TryGetValue(word, out string? knownDef))
                return (knownDef, "");

            // 1. Free Dictionary API (dictionaryapi.dev) ─ fast & free
            try
            {
                string url = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";
                var response = await http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var result = ParseFreeDictionary(json);
                    if (result.HasValue) return result.Value;
                }
            }
            catch { /* fall through */ }

            // 2. Wordnik API (no key needed for basic lookups via text endpoint)
            try
            {
                string url = $"https://api.wordnik.com/v4/word.json/{word}/definitions?limit=1&api_key=a2a73e7b947cad1a63d1a5a56a3bab5dc5f35e46f9d58ef3e7a1e90faa94d38e";
                var response = await http.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    using var doc = System.Text.Json.JsonDocument.Parse(json);
                    if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0)
                    {
                        var first = doc.RootElement[0];
                        string pos = first.TryGetProperty("partOfSpeech", out var p) ? p.GetString() ?? "" : "";
                        string text = first.TryGetProperty("text", out var t) ? t.GetString() ?? "" : "";
                        if (!string.IsNullOrWhiteSpace(text))
                            return ($"({pos}) {System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", "")}", "");
                    }
                }
            }
            catch { /* fall through */ }

            // 3. Sacred Fallback
            return (GetSacredFallback(word), "");
        }

        private static (string definition, string synonyms)? ParseFreeDictionary(string json)
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.ValueKind != System.Text.Json.JsonValueKind.Array || root.GetArrayLength() == 0) return null;
                var entry = root[0];
                if (!entry.TryGetProperty("meanings", out var meanings) || meanings.GetArrayLength() == 0) return null;
                var meaning = meanings[0];
                string pos = meaning.TryGetProperty("partOfSpeech", out var p) ? p.GetString() ?? "" : "";
                string synonyms = "";
                if (meaning.TryGetProperty("synonyms", out var syns) && syns.GetArrayLength() > 0)
                {
                    var list = new List<string>();
                    for (int i = 0; i < Math.Min(3, syns.GetArrayLength()); i++)
                        list.Add(syns[i].GetString() ?? "");
                    synonyms = string.Join(", ", list.Where(s => !string.IsNullOrWhiteSpace(s)));
                }
                if (!meaning.TryGetProperty("definitions", out var defs) || defs.GetArrayLength() == 0) return null;
                string defText = defs[0].TryGetProperty("definition", out var d) ? d.GetString() ?? "" : "";
                if (!string.IsNullOrWhiteSpace(defText))
                    return ($"({pos}) {defText}", synonyms);
                return null;
            }
            catch { return null; }
        }

        // ── RICH BUILT-IN LEXICON ──────────────────────────────────────────────────
        // Covers Greek/Latin letters, maritime lingo, archaic English, esoteric terms,
        // and short words the public APIs routinely reject or mis-define.
        private static readonly Dictionary<string, string> BuiltInLexicon = new(StringComparer.OrdinalIgnoreCase)
        {
            // Greek alphabet
            {"rho",   "(noun) The 17th letter of the Greek alphabet (Ρ, ρ); in mathematics, used to denote density, resistivity, and correlation."},
            {"phi",   "(noun) The 21st letter of the Greek alphabet (Φ, φ); the golden ratio (~1.618), a symbol of divine proportion."},
            {"chi",   "(noun) The 22nd letter of the Greek alphabet (Χ, χ); used in statistics (chi-squared) and as a symbol for life-force."},
            {"eta",   "(noun) The 7th letter of the Greek alphabet (Η, η); represents efficiency in physics."},
            {"psi",   "(noun) The 23rd letter of the Greek alphabet (Ψ, ψ); symbol of the soul in Pythagorean tradition."},
            {"tau",   "(noun) The 19th letter of the Greek alphabet (Τ, τ); represents the circle constant (2π) in mathematics."},
            {"xi",    "(noun) The 14th letter of the Greek alphabet (Ξ, ξ); used in particle physics."},
            {"mu",    "(noun) The 12th letter of the Greek alphabet (Μ, μ); denotes microns, vacuum permeability, and mean value."},
            {"nu",    "(noun) The 13th letter of the Greek alphabet (Ν, ν); denotes frequency and kinematic viscosity."},
            {"theta", "(noun) The 8th letter of the Greek alphabet (Θ, θ); used to denote angles in geometry; sacred in mystery schools."},
            {"alpha", "(noun) The 1st letter of the Greek alphabet; the beginning, the first, the prime origin of all sequences."},
            {"beta",  "(noun) The 2nd letter of the Greek alphabet; the second force, a qualifier or test state."},
            {"gamma", "(noun) The 3rd letter of the Greek alphabet (Γ, γ); symbol of electromagnetic radiation and Euler–Mascheroni constant."},
            {"delta", "(noun) The 4th letter of the Greek alphabet (Δ, δ); denotes change or difference in mathematics and science."},
            {"sigma", "(noun) The 18th letter of the Greek alphabet (Σ, σ); symbol of summation; standard deviation in statistics."},
            {"omega", "(noun) The 24th and final letter of the Greek alphabet (Ω, ω); the end, the totality, the completion of all cycles."},
            {"zeta",  "(noun) The 6th letter of the Greek alphabet (Ζ, ζ); used in mathematics for the Riemann zeta function."},
            {"iota",  "(noun) The 9th letter of the Greek alphabet; a very small quantity; a jot. 'Not one iota of doubt.'"},
            // Latin & archaic
            {"por",   "(archaic preposition) Through, by means of — from Latin 'per'; used in old legal and alchemical texts to mean 'via the path of'."},
            {"tho",   "(archaic conjunction) Archaic spelling of 'though'; used in poetic and esoteric texts to introduce a condition or concession."},
            {"pro",   "(noun/prefix) In favor of; a professional; from Latin, meaning 'for' or 'on behalf of'."},
            {"hor",   "(archaic noun) Hour; from Old French 'hore'; a moment in time, a measured beat of existence."},
            {"ser",   "(archaic/esoteric noun) A title of address; also a unit of weight in the Indian subcontinent; 'the one who is'."},
            {"res",   "(Latin noun) Thing, matter, affair — used in legal Latin: 'res ipsa loquitur' (the thing speaks for itself)."},
            {"ers",   "(plural noun) Archaic third-person plural of 'to err'; from Old Norse; used in dialect to mean 'they wander'."},
            // Maritime & nautical
            {"dhow",  "(noun) A traditional Arab sailing vessel with a lateen sail; used for centuries in the Indian Ocean trade routes."},
            {"dhows", "(noun, plural) Multiple Arab sailing vessels; ancient ships of commerce crossing sacred seas."},
            {"port",  "(noun) The left side of a vessel when facing forward; a harbor of shelter; a gateway of entry."},
            {"prow",  "(noun) The pointed front of a ship; the first part to cut through the water; the bold face of the journey."},
            {"keel",  "(noun) The lowest central structural beam of a ship; the spine of the vessel; what keeps it true and level."},
            // Esoteric / Wiccan / alchemical
            {"haka",  "(noun) A ceremonial Māori challenge or war dance; a powerful invocation of ancestral energy and identity."},
            {"hakas", "(plural noun) Multiple haka performances; repeated invocations of ancestral power."},
            {"shaka", "(noun) In Hawaiian culture, a gesture of aloha and spiritual connection; a symbol of unity and presence."},
            {"lore",  "(noun) A body of traditions, knowledge, and stories passed down within a culture; the accumulated wisdom of a lineage."},
            {"rune",  "(noun) A letter of ancient Germanic alphabets; a mystery, a secret, a carved symbol of magical intent."},
            {"sigil", "(noun) A symbol with magical significance; a seal used in ceremonial magic to represent a specific intent or entity."},
            {"hex",   "(noun/verb) A magical spell, especially a curse; to bewitch or enchant; from Old German 'Hexe' (witch)."},
            {"rite",  "(noun) A ceremonial act prescribed by ritual or custom; a sacred practice marking a threshold."},
            {"glyph", "(noun) A carved or inscribed symbol; a hieroglyph; any symbol bearing a hidden meaning."},
            {"aura",  "(noun) The distinctive quality or atmosphere surrounding a person or thing; in esoteric traditions, the luminous field of subtle energy."},
            {"orb",   "(noun) A sphere or globe; in mysticism, a spherical manifestation of spirit energy captured in photographs of sacred spaces."},
            {"weld",  "(verb) To join metals by heat; to fuse into a permanent bond; to unite two truths into one."},
            {"harp",  "(noun) A stringed instrument of great antiquity; in Celtic lore, the instrument of bards whose music could alter the fabric of reality."},
            // Common short words APIs routinely fail on
            {"ors",   "(conjunction/plural) Plural of 'or'; alternative branches in logic; the multiple paths before a crossroads."},
            {"roc",   "(noun) A mythical giant bird of prey from Arabian mythology, said to be large enough to carry elephants."},
            {"ohm",   "(noun) The SI unit of electrical resistance; symbol Ω; named after physicist Georg Ohm."},
            {"cot",   "(noun) A small, portable bed; a shelter for livestock; a light resting place on a journey."},
            {"hors",  "(French/archaic preposition) Outside of, beyond — as in 'hors de combat' (out of the fight)."},
            {"pht",   "(archaic interjection) An expression of dismissal or contempt in Elizabethan English; the sound of something discarded."},
            {"tph",   "(abbreviation/esoteric) Theosophy shorthand; thousands per hour in transit; a frequency marker."},
            {"rct",   "(acronym) Randomized Controlled Trial; the gold standard of empirical testing; the crucible of proof."},
        };

        /// <summary>
        /// Micro AI Heuristic: use the Wiccan elemental affirmation and symbolic properties
        /// to describe the word's 'vibration' when it's not in any dictionary.
        /// </summary>
        private static string GetSacredFallback(string word)
        {
            var analysis = NumerologyEngine.AnalyzeWord(word);
            string elements = analysis.ElementalTone;
            string tone = analysis.NarrativeTone.ToLower();
            return $"(esoteric) A rare sigil of {elements} resonance, vibrating with {tone} energy. In the Oracle's weave, it manifests: {NumerologyEngine.GetWiccanAffirmation(analysis.PythagoreanRoot).Replace(".", "")} — channeled through the opening letter '{word.ToUpper()[0]}'.";
        }
    }
}
