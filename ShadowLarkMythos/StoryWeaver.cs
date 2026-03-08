using Catalyst;
using Mosaik.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadowLarkMythos
{
    // ═══════════════════════════════════════════════════════════════════════════
    //  STORY WEAVER — Sacred Geometry Narrative Engine
    // ═══════════════════════════════════════════════════════════════════════════
    //
    //  Each word is analyzed LETTER BY LETTER using the NumerologyEngine.
    //  The story is built in three layers:
    //
    //    LAYER 1 — LITERAL ROLE (Part-of-Speech via Catalyst NLP)
    //      Determines if the word is a Name, Action, Environment, or Property.
    //
    //    LAYER 2 — SACRED MATHEMATICS
    //      Pythagorean root sets the EMOTIONAL TONE of the sentence.
    //      Fibonacci spiral weight sets the INTENSITY (seed → turning point → destiny).
    //      φ-alignment adds a "cosmic emphasis" line if the word is φ-resonant.
    //
    //    LAYER 3 — WICCAN / MASONIC SYMBOLISM
    //      Dominant element shapes the poetic imagery (fire = active, water = reflective).
    //      Sacred geometry shape provides the visual metaphor for the moment.
    //      Planet provides the spiritual authority governing this beat.
    //
    //  The result: a sentence-or-two per word that reads as genuine mythopoetic prose —
    //  a spiraling prophecy where letters ARE the architecture of the story itself.
    //
    // ═══════════════════════════════════════════════════════════════════════════
    public class SynthesisData
    {
        public string HeaderText { get; set; } = string.Empty;
        public string OneLineStory { get; set; } = string.Empty;
        public string NumerologySummary { get; set; } = string.Empty;
        public string FullStory { get; set; } = string.Empty;
        public string FooterText { get; set; } = string.Empty;
    }

    public class StoryWeaver
    {
        private Pipeline? nlp;

        public StoryWeaver(Pipeline? pipeline)
        {
            this.nlp = pipeline;
        }

        public async Task<string> WeaveLineAsync(string word)
        {
            // Step 1: Get full sacred geometry word analysis (all letters individually)
            var analysis = NumerologyEngine.AnalyzeWord(word);

            // Step 2: NLP part-of-speech tagging for narrative role (graceful fallback if NLP unavailable)
            string pos = "NOUN";
            if (nlp != null)
            {
                var doc = new Document(word, Mosaik.Core.Language.English);
                nlp.ProcessSingle(doc);
                var tokens = doc.ToTokenList().ToList();
                pos = tokens.FirstOrDefault()?.POS.ToString() ?? "NOUN";
            }
            string role = GetRole(pos, word);

            // Step 3: Build letter-by-letter sacred breakdown
            var letterBreakdown = BuildLetterBreakdown(analysis);

            // Step 4: Weave the narrative sentence
            string narrative = GenerateNarrative(word, role, analysis);

            var sb = new StringBuilder();
            sb.AppendLine($"《 {word.ToUpper()} 》");
            sb.AppendLine($"  Root: {analysis.PythagoreanRoot} · {analysis.NarrativeTone}");
            string dominantPlanet = analysis.Letters.Any() 
                ? analysis.Letters.GroupBy(l => NumerologyEngine.GetPlanet(l.PythagoreanValue)).OrderByDescending(g => g.Count()).First().Key 
                : "None";
            sb.AppendLine($"  Element: {analysis.ElementalTone} · Planet: {dominantPlanet}");
            sb.AppendLine($"  Spiral Weight: {analysis.SpiralWeight} · Geometry: {analysis.SacredGeomNote}");
            if (analysis.IsPhiAligned)
                sb.AppendLine($"  φ ✦ PHI-ALIGNED (deviation {analysis.PhiResonance:F3}) — this word vibrates in divine proportion");
            sb.AppendLine($"  {letterBreakdown}");
            sb.AppendLine();
            sb.Append($"  ✦ {narrative}");
            return sb.ToString();
        }

        private string BuildLetterBreakdown(WordAnalysis analysis)
        {
            // Show per-letter: letter(position) = Pythagorean → Fib(pos) × φ = weight
            // Example: S(1)=1[☉Sun,🔥Fire,F1=1,φw=1.618]  H(2)=8[♂Mars,🌍Earth,F2=1,φw=12.944]...
            var parts = analysis.Letters.Select(l =>
                $"{l.Letter}({l.Position})={l.PythagoreanValue}[{l.Planet},{l.Element},F{l.Position}={l.FibonacciAtPosition},φ={l.PhiWeight:F2}]"
            );
            return string.Join("  ", parts);
        }

        private string GetRole(string pos, string word)
        {
            if (char.IsUpper(word[0]) && word.Length > 1) return "NAME";
            return pos switch
            {
                "VERB"  => "ACTION",
                "ADJ"   => "PROPERTY",
                "PROPN" => "NAME",
                "NOUN"  => "ENTITY",
                _       => "ENTITY"
            };
        }

        private string GenerateNarrative(string word, string role, WordAnalysis analysis)
        {
            // Pull the richest letter for emphasis: highest Fibonacci weight × Pythagorean value
            var peakLetter = analysis.Letters.Any() 
                ? analysis.Letters.OrderByDescending(l => l.FibonacciAtPosition * l.PythagoreanValue).First()
                : null;

            // Fibonacci intensity tier
            string fibMeaning = NumerologyEngine.GetFibonacciMeaning(analysis.SpiralWeight > 0
                ? analysis.SpiralWeight % 89 // wrap to nearest sequence member
                : 1);

            string wiccanSeed = NumerologyEngine.GetWiccanAffirmation(analysis.PythagoreanRoot);
            string masonicNote = NumerologyEngine.GetMasonicMeaning(analysis.PythagoreanRoot);

            string phiLine = analysis.IsPhiAligned
                ? $" The gods recognize this shape — it echoes φ, the divine proportion hidden in every spiral shell and galaxy arm."
                : "";

            string narrative = role switch
            {
                "NAME" =>
                    $"{word} enters the spiral bearing the root vibration of {analysis.PythagoreanRoot}: {analysis.NarrativeTone}. " +
                    $"Their very name encodes the {analysis.ElementalTone} element" + 
                    (peakLetter != null ? $", and their peak letter '{peakLetter.Letter}' (F{peakLetter.Position}={peakLetter.FibonacciAtPosition}) anchors them to {masonicNote}. " : ". ") +
                    $"{wiccanSeed}{phiLine}",

                "ACTION" =>
                    $"The act of '{word}' cleaves the timeline. {fibMeaning} " +
                    $"Driven by the {analysis.ElementalTone} current and the root-{analysis.PythagoreanRoot} vibration of {analysis.NarrativeTone}, " +
                    (peakLetter != null ? $"its peak spiral force erupts at position {peakLetter.Position} ('{peakLetter.Letter}', φw={peakLetter.PhiWeight:F3}). " : " ") +
                    $"{wiccanSeed}{phiLine}",

                "PROPERTY" =>
                    $"The quality '{word}' descends like a veil — {analysis.NarrativeTone} made tangible. " +
                    $"Its {analysis.ElementalTone} nature and geometry of '{analysis.SacredGeomNote}' shape the atmosphere of this beat. {wiccanSeed}{phiLine}",

                _ =>
                    $"The manifestation known as '{word}' emerges from the Fibonacci spiral at weight {analysis.SpiralWeight}. " +
                    $"Root {analysis.PythagoreanRoot} ({analysis.NarrativeTone}) governs its essence, " +
                    $"aligned with the {analysis.ElementalTone} element" + 
                    (peakLetter != null ? $" and {peakLetter.Planet}. " : ". ") +
                    $"{masonicNote}. {wiccanSeed}{phiLine}"
            };

            return narrative;
        }
        private string GetEsotericMeaning(string word)
        {
            string w = word.ToLowerInvariant();
            
            // Fauna / Beasts
            if (w == "hawk" || w == "falcon" || w == "eagle") return "The unseen watcher, swift truth from the sky.";
            if (w == "owl") return "The silent observer, wisdom born in the dark.";
            if (w == "lark" || w == "robin" || w == "bird") return "The herald of dawn, the rising song.";
            if (w == "wolf" || w == "dog" || w == "hound") return "The loyal guardian, the instinct of the pack.";
            if (w == "bear" || w == "boar") return "The primal force, unyielding earth power.";
            if (w == "snake" || w == "serpent" || w == "viper") return "The coil of transformation, shedding the old.";
            
            // Celestial & Nature
            if (w == "sun" || w == "star" || w == "light") return "The illuminating truth, the source of clarity.";
            if (w == "moon" || w == "night" || w == "dark") return "The receptive mystery, the realm of intuition.";
            if (w == "shadow") return "The hidden mirror, the truth that follows you.";
            if (w == "storm" || w == "wind" || w == "rain") return "The cleansing chaos, sweeping away stagnation.";
            if (w == "tree" || w == "root" || w == "wood") return "The ancient anchor, drawing wisdom from the depths.";
            if (w == "fire" || w == "flame") return "The purifying forge, raw creative destruction.";
            if (w == "ash" || w == "dust") return "The final remnant, what remains after the purifying flame.";
            
            // Concepts & Properties
            if (w == "dorsal" || w == "back" || w == "rear") return "The unseen side, the arc of what is behind you.";
            if (w == "law" || w == "rule" || w == "order") return "The cosmic boundary, the undeniable structure.";
            if (w == "word" || w == "song" || w == "voice") return "The spoken spell, the vibration that weaves reality.";
            if (w == "gold" || w == "silver" || w == "iron") return "The tempered spirit, alchemy of the soul.";
            if (w == "lord" || w == "king" || w == "crown") return "The seat of authority, mastering the physical plane.";
            if (w == "old" || w == "ancient" || w == "past") return "The echoes of ancestors, wisdom of the closed cycle.";
            if (w == "new" || w == "young" || w == "fresh") return "The unwritten dawn, the first breath of potential.";
            
            // Actions
            if (w == "run" || w == "fly" || w == "move") return "The acceleration of fate, momentum undeniable.";
            if (w == "see" || w == "look" || w == "watch") return "The piercing gaze, stripping away illusion.";
            if (w == "cut" || w == "break" || w == "tear") return "The severing of ties, a necessary ending.";
            if (w == "lards" || w == "fat" || w == "rich") return "The heavy accumulation, stores of excess energy.";
            if (w == "wards" || w == "guard" || w == "shield") return "The circle of protection, repelling the outer chaos.";

            // Dynamic Fallback using NLP and Numerology
            var doc = new Document(word, Mosaik.Core.Language.English);
            nlp.ProcessSingle(doc);
            var tokens = doc.ToTokenList().ToList();
            string pos = tokens.FirstOrDefault()?.POS.ToString() ?? "NOUN";
            var root = NumerologyEngine.AnalyzeWord(word).PythagoreanRoot;
            
            return pos switch {
                "VERB" => $"The cosmic act of manifestation (Root {root}).",
                "ADJ" => $"The qualitative vibration veiling the truth (Root {root}).",
                _ => $"An archetypal current of raw energy (Root {root})."
            };
        }

        public SynthesisData GenerateShamanisticSynthesis(string input, List<string> anagrams)
        {
            var data = new SynthesisData();

            if (anagrams.Count == 0) 
            {
                data.HeaderText = "The void is silent.";
                return data;
            }

            // Standard hardcoded overrides (Shadowlark, Psychowolf) should still work but they are handled by their own logic flow.
            // For everyone else, we build the "Natural Neural Myth".

            // 1. Analyze the input and all anagram components
            var inputAnalysis = NumerologyEngine.AnalyzeWord(input);
            var allAnagramWords = anagrams.SelectMany(a => a.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct().ToList();
            
            // Generate lore for every unique word in the anagram pool
            var wordLore = new Dictionary<string, (string meaning, string noun, string verb, string tone)>();
            foreach (var w in allAnagramWords)
            {
                string wl = w.ToLowerInvariant();
                string m = GetEsotericMeaning(wl);
                var analysis = NumerologyEngine.AnalyzeWord(wl);
                string noun = GetArchetypeNoun(wl, analysis.ElementalTone, analysis.PythagoreanRoot);
                string verb = GetArchetypeVerb(analysis.ElementalTone, analysis.PythagoreanRoot);
                string tone = GetEsotericTone(analysis.PythagoreanRoot);
                wordLore[wl] = (m, noun, verb, tone);
            }

            // ── PANEL 3 SECTION 1: HEADER ──────────────────────────────────────────
            var sbHeader = new StringBuilder();
            sbHeader.AppendLine($"✨ THE ORACLE SPEAKS: {input.ToUpper()} ✨");
            sbHeader.AppendLine();
            sbHeader.AppendLine($"The vibration of '{input.ToUpper()}' fractures into {anagrams.Count} sacred mirrors.");
            sbHeader.AppendLine($"Elemental Current: {inputAnalysis.ElementalTone.ToUpper()} · Root: {inputAnalysis.PythagoreanRoot} ({inputAnalysis.NarrativeTone})");
            data.HeaderText = sbHeader.ToString();

            // ── PANEL 3 SECTION 2: THE LEXIGRAM (Panel 1 Breakdown) ──────────────────
            // "The Lexigram is supposed to show a few lines of the anagram (few lines of panel 1) 
            // and break them down into english. and do this until there are no lines left from panel 1."
            var sbLex = new StringBuilder();
            sbLex.AppendLine("🔍 THE LEXIGRAM BREAKDOWN");
            sbLex.AppendLine("(Deciphering the individual markers of Panel 1)");
            sbLex.AppendLine();

            foreach (var anagram in anagrams)
            {
                sbLex.AppendLine($"『 {anagram.ToUpper()} 』");
                var words = anagram.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var w in words)
                {
                    var wl = w.ToLowerInvariant();
                    if (wordLore.TryGetValue(wl, out var lore))
                    {
                        sbLex.AppendLine($"  ↳ {w.ToUpper()}: {lore.meaning.TrimEnd('.')}.");
                        sbLex.AppendLine($"    Esoteric Role: {lore.noun} — it {lore.verb} with {lore.tone}.");
                    }
                }
                sbLex.AppendLine("");
            }
            data.NumerologySummary = sbLex.ToString();

            // ── PANEL 3 SECTION 3: FULL STORY (Line-by-line literal anagram translation) ────────────────
            // Each line from Panel 1 becomes its own paragraph of personified shamanistic prose.
            // The literal meaning of each word in the anagram drives the narrative — not templates.
            var sbStory = new StringBuilder();
            sbStory.AppendLine("──────────────────────────────────────────────────");
            sbStory.AppendLine("📜 THE FULL VIBRATION");
            sbStory.AppendLine("");

            for (int i = 0; i < anagrams.Count; i++)
            {
                var anagram = anagrams[i];
                var words = anagram.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                
                // Use the esoteric meanings to seed the narration
                var wordMeanings = words
                    .Select(w => wordLore.TryGetValue(w.ToLowerInvariant(), out var l) ? l : (meaning: "a hidden current of unformed energy", noun: w, verb: "stirs", tone: "the deepest mystery"))
                    .ToList();

                // Build a unique paragraph per anagram line driven by the literal words
                sbStory.AppendLine($"[ {anagram.ToUpper()} ]");

                var lineSb = new StringBuilder();
                
                // The narrative role of each position varies:
                // Word 1 = the subject/protagonist force
                // Word 2 = the force it acts upon or with
                // Word 3+ = the context / environment / witness
                
                if (words.Length == 1)
                {
                    var lore = wordMeanings[0];
                    string w = words[0];
                    var analysis = NumerologyEngine.AnalyzeWord(w);
                    string func = GetNarrativeFunction(w, analysis.PythagoreanRoot);
                    string tone = GetEsotericTone(analysis.PythagoreanRoot);
                    lineSb.AppendLine($"{Capitalize(lore.noun)} stands alone — {func}. It carries the weight of {tone}. Its very presence reshapes the current of {inputAnalysis.ElementalTone.ToLower()} that flows through '{input.ToUpper()}'.");
                }
                else if (words.Length == 2)
                {
                    var l1 = wordMeanings[0];
                    var l2 = wordMeanings[1];
                    var a1 = NumerologyEngine.AnalyzeWord(words[0]);
                    var a2 = NumerologyEngine.AnalyzeWord(words[1]);
                    string verb1 = GetArchetypeVerb(a1.ElementalTone, a1.PythagoreanRoot);
                    string tone2 = GetEsotericTone(a2.PythagoreanRoot);
                    string witch = GetWitchPhrase(words[0], a1.PythagoreanRoot);
                    
                    lineSb.AppendLine($"{Capitalize(l1.noun)} {verb1} — and in that motion, {l2.noun.ToLower()} is awakened. {Capitalize(l1.meaning.TrimEnd('.'))}. {Capitalize(l2.meaning.TrimEnd('.'))}. Together they become {witch}, and the vibration resolves into {tone2}.");
                }
                else
                {
                    // 3+ words: a full scene with subject, object, and context
                    var l1 = wordMeanings[0];
                    var l2 = wordMeanings[1];
                    var a1 = NumerologyEngine.AnalyzeWord(words[0]);
                    var a2 = NumerologyEngine.AnalyzeWord(words[1]);
                    string verb1 = GetArchetypeVerb(a1.ElementalTone, a1.PythagoreanRoot);
                    string tone1 = GetEsotericTone(a1.PythagoreanRoot);
                    
                    lineSb.AppendLine($"{Capitalize(l1.noun)} {verb1} through {l2.noun.ToLower()}. {Capitalize(l1.meaning.TrimEnd('.'))}; {l2.meaning.ToLower().TrimEnd('.')}.");

                    for (int j = 2; j < words.Length; j++)
                    {
                        var lx = wordMeanings[j];
                        var ax = NumerologyEngine.AnalyzeWord(words[j]);
                        string verbx = GetArchetypeVerb(ax.ElementalTone, ax.PythagoreanRoot);
                        lineSb.AppendLine($"In the background, {lx.noun.ToLower()} {verbx} — {lx.meaning.ToLower().TrimEnd('.')}.");
                    }
                    
                    lineSb.AppendLine($"The full weight of this revelation is {tone1}.");
                }

                sbStory.AppendLine(lineSb.ToString().TrimEnd());
                sbStory.AppendLine("");
            }

            sbStory.AppendLine("──────────────────────────────────────────────────");
            data.FullStory = sbStory.ToString();

            // ── PANEL 3 SECTION 4: SYNOPSIS (Genuine narrative summary of the Full Story) ─────────────
            // Walk the actual story beats and distill them into a 2-3 sentence summary.
            var synopsisBeats = new List<string>();
            for (int i = 0; i < Math.Min(anagrams.Count, 6); i++) // sample up to 6 beats
            {
                var words = anagrams[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var mainWord = words[0].ToLowerInvariant();
                if (wordLore.TryGetValue(mainWord, out var lore))
                {
                    string subject = lore.noun;
                    string action  = lore.verb;
                    synopsisBeats.Add($"{subject} {action}");
                }
            }

            // Opening: first protagonist emerges
            var firstWords2 = anagrams[0].Split(' ');
            var lastWords2   = anagrams.Last().Split(' ');
            string firstNoun = wordLore.TryGetValue(firstWords2[0].ToLower(), out var fLore) ? fLore.noun.ToLower() : firstWords2[0];
            string lastNoun  = wordLore.TryGetValue(lastWords2[0].ToLower(), out var lLore) ? lLore.noun.ToLower() : lastWords2[0];
            string midBeats  = synopsisBeats.Count > 2
                ? string.Join(", ", synopsisBeats.Skip(1).Take(synopsisBeats.Count - 2).Select(b => b.ToLower()))
                : (synopsisBeats.Count > 1 ? synopsisBeats[1].ToLower() : "hidden forces stir");

            string dominantElement = inputAnalysis.ElementalTone.Split(' ').Last().ToLower(); // e.g. "fire", "water"
            string overallTone2    = GetEsotericTone(inputAnalysis.PythagoreanRoot);

            data.OneLineStory =
                $"Born from the vibration of '{input.ToUpper()}', {firstNoun} rises as the first force — " +
                $"drawing the full current of {dominantElement} through {anagrams.Count} woven echoes. " +
                $"As the myth unfolds, {midBeats}, each beat a fractal of the source. " +
                $"The arc closes with {lastNoun}: a truth that is {overallTone2}.";

            data.FooterText = "EVERYTHING REPRESENTS. REPRESENTS IS EVERYTHING. THE STORY IS SEALED.";
            
            return data;
        }


        // ── MICRO-AI HELPER ENGINES ─────────────────────────────────────────────────

        /// <summary>Returns an archetype noun unique to the word's elemental/root profile.</summary>
        private string GetArchetypeNoun(string word, string element, int root)
        {
            string w = word.ToLowerInvariant();

            // Direct word -> archetype map (expands on GetEsotericMeaning)
            var nouns = new Dictionary<string, string> {
                {"hawk","The Unseen Watcher"},{"eagle","The Sovereign Sky"},{"falcon","The Swift Truth"},
                {"owl","The Oracle of Night"},{"lark","The Herald of Dawn"},{"dove","The Covenant Bearer"},
                {"raven","The Memory Keeper"},{"crow","The Trickster at the Gate"},
                {"wolf","The Pack Mind"},{"fox","The Cunning Path"},{"bear","The Primal Earth"},
                {"lion","The Solar Sovereign"},{"snake","The Coiled Renewal"},{"dragon","The Ancient Fire"},
                {"shadow","The Hidden Mirror"},{"light","The Revealing Truth"},{"dark","The Receptive Void"},
                {"moon","The Dream Tide"},{"sun","The Blazing Authority"},{"star","The Fixed Witness"},
                {"storm","The Cleansing Chaos"},{"fire","The Purifying Forge"},{"water","The Flowing Memory"},
                {"earth","The Ancient Anchor"},{"wind","The Carrier of Signals"},{"ash","The Final Remnant"},
                {"law","The Cosmic Boundary"},{"word","The Spoken Spell"},{"soul","The Eternal Passenger"},
                {"gold","The Alchemical Prize"},{"iron","The Tempered Will"},{"stone","The Patient Record"},
                {"door","The Threshold Keeper"},{"gate","The Guardian of Passage"},{"key","The Secret Authority"},
                {"lord","The Seat of Power"},{"king","The Sovereign of the Known"},{"path","The Deliberate Way"},
                {"river","The Time Made Visible"},{"tree","The Memory of Centuries"},{"root","The Unseen Source"},
                {"hoard","The Hidden Treasury"},{"walk","The Ritual Procession"},{"walks","The Ritual in Motion"}
            };

            if (nouns.TryGetValue(w, out string? n)) return n;

            // Element + root fallback
            string elementBase = element switch {
                string e when e.Contains("fire") => root % 2 == 0 ? "The Fire-Forged Truth" : "The Consuming Revelation",
                string e when e.Contains("water") => root % 2 == 0 ? "The Deep Current" : "The Tidal Force",
                string e when e.Contains("earth") => root % 2 == 0 ? "The Stone of Ages" : "The Living Root",
                string e when e.Contains("air") => root % 2 == 0 ? "The Wind Between Worlds" : "The Carried Seed",
                _ => root % 2 == 0 ? "The Etheric Presence" : "The Unbound Archetype"
            };
            return elementBase;
        }

        /// <summary>Returns a present-tense verb unique to element and root.</summary>
        private string GetArchetypeVerb(string element, int root)
        {
            string[][] verbMatrix = {
                new[]{"ignites","burns","consumes","illuminates","forges"},   // fire
                new[]{"flows","dissolves","reflects","surges","erodes"},       // water
                new[]{"anchors","endures","roots","rises","trembles"},         // earth
                new[]{"carries","drifts","scatters","sweeps","whispers"},      // air
                new[]{"vibrates","pulses","resonates","shifts","awakens"}      // void/other
            };
            int row = element switch {
                string e when e.Contains("fire") => 0,
                string e when e.Contains("water") => 1,
                string e when e.Contains("earth") => 2,
                string e when e.Contains("air") => 3,
                _ => 4
            };
            return verbMatrix[row][root % verbMatrix[row].Length];
        }

        /// <summary>Returns a poetic one-line tone description for a Pythagorean root.</summary>
        private string GetEsotericTone(int root) => root switch {
            1 => "a singular unbroken force that stands at the origin of all things",
            2 => "a duality holding the tension between revealed and concealed",
            3 => "a triune weave of beginning, middle, and the echo that follows",
            4 => "an immovable foundation on which greater structures rest",
            5 => "a wild and unpredictable current that answers to no fixed form",
            6 => "a harmonic convergence of opposing forces into beauty",
            7 => "a sacred mystery known only to those who have stood at the threshold",
            8 => "an infinite loop of cause and consequence, spiraling upward",
            9 => "the completion of a great arc, the final note of a cosmic chord",
            _ => "an unmeasured depth beneath the surface of ordinary meaning"
        };

        /// <summary>Returns a narrative function line (what the word DOES in the story).</summary>
        private string GetNarrativeFunction(string word, int root) => root switch {
            1 => $"the initiator — it sparks what cannot begin without it",
            2 => $"the balancer — it holds competing forces apart so both may breathe",
            3 => $"the weaver — it binds three threads into a single cord of meaning",
            4 => $"the builder — it lays the stone on which the next truth stands",
            5 => $"the wanderer — it cannot be contained and refuses all familiar roads",
            6 => $"the healer — it restores what the journey broke along the way",
            7 => $"the seer — it perceives what lies beyond the visible layer",
            8 => $"the sovereign — it governs the outcome with absolute authority",
            9 => $"the elder — it carries the full weight of every completed cycle",
            _ => $"the undefined — it operates outside the numbered laws of fate"
        };

        /// <summary>Returns a witchy atmospheric phrase tied to word + root.</summary>  
        private string GetWitchPhrase(string word, int root)
        {
            string[] moonPhrases = {"the tide that cannot be refused","the dream that walks backward through time","the ritual called without a circle","the oracle before the question is spoken","the flame that shows truth by what it shadows"};
            string[] earthPhrases = {"the stone beneath the altar","the root older than the tree it feeds","the buried seed that remembers summer","the furrow the plow leaves in sacred ground","the anchor dropped in the deepest place"};
            string[] firePhrases = {"the spark before the intention","the light that reveals by consuming the dark","the forge that perfects by destroying","the solstice bonfire at the peak of power","the candle that guides across the threshold"};
            string[] airPhrases = {"the breath between the words","the signal rising on the morning wind","the feather that carries the message across","the invisible path the hawk follows home","the whisper louder than any shout"};

            var w = NumerologyEngine.AnalyzeWord(word);
            string[][] pool = w.ElementalTone.Contains("fire") ? new[]{firePhrases} :
                              w.ElementalTone.Contains("water") ? new[]{moonPhrases} :
                              w.ElementalTone.Contains("earth") ? new[]{earthPhrases} : new[]{airPhrases};
            return pool[0][root % pool[0].Length];
        }

        private static string Capitalize(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);
    }
}
