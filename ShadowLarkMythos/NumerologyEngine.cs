using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShadowLarkMythos
{
    // ═══════════════════════════════════════════════════════════════════════════
    //  SACRED NUMEROLOGY ENGINE — Wiccan, Masonic, and Sacred Geometry Edition
    // ═══════════════════════════════════════════════════════════════════════════
    //
    //  This engine synthesizes three esoteric traditions:
    //
    //  1. PYTHAGOREAN NUMEROLOGY (roots in Freemasonry / Western mysticism)
    //     Letters reduced to digits 1–9 using the Pythagorean wheel.
    //     Masonic tradition holds that "God geometrizes" — every number is a
    //     a vibration within the Grand Architect's lattice. The 3-4-5 triangle
    //     (47th Problem of Euclid) is literally the Past Master's Jewel.
    //
    //  2. WICCAN ELEMENTAL GEMATRIA
    //     Wicca maps letters to elemental forces (Fire, Water, Air, Earth, Spirit)
    //     via serial English-Qabalah correspondences. Each letter carries not just
    //     a number but an elemental resonance, a planet, and a magical intention.
    //     Repeated letters become "echo chants" — motifs of fate in the spell.
    //
    //  3. FIBONACCI SPIRAL + GOLDEN RATIO (φ = 1.618033...)
    //     The Fibonacci sequence (F(n) = F(n-1) + F(n-2)) mirrors the sacred
    //     spiral found in seashells, galaxy arms, and rose petals. Each letter
    //     is assigned its POSITIONAL Fibonacci number: the 1st letter gets F(1),
    //     the 2nd gets F(2), etc. The PRODUCT of those values forms the word's
    //     "spiral weight". φ-deviation measures how close the word's letter ratios
    //     are to divine proportion — closer to 0 = "φ-aligned" = prophecy-grade.
    //
    // ═══════════════════════════════════════════════════════════════════════════

    public record LetterAnalysis(
        char Letter,
        int Position,            // 1-indexed position in word
        int PythagoreanValue,    // 1-9 reduced value
        long FibonacciAtPosition,// Fibonacci number at this letter's position
        double PhiWeight,        // letter's Pythagorean value × φ
        string Element,          // Wiccan elemental correspondence
        string Planet,           // Planetary resonance (Masonic/Hermetic)
        string MasonicMeaning,   // brief Masonic/sacred meaning for this value
        string WiccanAffirmation // poetic Wiccan sentence for this letter
    );

    public record WordAnalysis(
        string Word,
        List<LetterAnalysis> Letters,
        int PythagoreanRoot,     // final reduced root (1-9) for the whole word
        long SpiralWeight,       // sum of all Fibonacci weights for letters
        double PhiResonance,     // how close the word string patterns are to φ
        bool IsPhiAligned,       // <0.15 deviation = "φ-aligned"
        string ElementalTone,    // dominant element of the word
        string NarrativeTone,    // emotional tone from the root numeral
        string SacredGeomNote    // note on what sacred geometry shape this evokes
    );

    public static class NumerologyEngine
    {
        public static readonly double Phi = 1.6180339887498948482;

        // The classic Fibonacci sequence pre-generated to position 40
        // (no word will ever be 40 letters long — but the spiral goes on forever)
        private static readonly long[] Fibonacci = GenerateFibonacci(40);

        private static long[] GenerateFibonacci(int count)
        {
            var f = new long[count];
            f[0] = 1; f[1] = 1;
            for (int i = 2; i < count; i++) f[i] = f[i - 1] + f[i - 2];
            return f;
        }

        // ── PYTHAGOREAN TABLE ─────────────────────────────────────────────────
        // Freemasonry explicitly uses the Greek Pythagorean reduction, where
        // A=1 through Z=9 cyclically. The Lodge uses this to verify the
        // "harmonic resonance" of candidate names and ritual words.
        public static int PythagoreanValue(char c)
        {
            if (!char.IsLetter(c)) return 0;
            return (char.ToUpper(c) - 'A') % 9 + 1;
        }

        // Reduce any integer to a single digit 1-9 (as Masonic tradition)
        public static int Reduce(int n)
        {
            while (n > 9) { int s = 0; while (n > 0) { s += n % 10; n /= 10; } n = s; }
            return n;
        }

        // ── WICCAN ELEMENTAL CORRESPONDENCE ──────────────────────────────────
        // In Wicca, the five classic elements (Earth, Air, Fire, Water, Spirit/Aether)
        // correspond to the pentagram's five points. Letters are assigned elements
        // based on their Pythagorean value grouped by classic elemental numerology:
        //   1, 5 → Fire   (will, initiation, the Wand suit in Tarot)
        //   2, 6 → Water  (emotion, the Cup suit, Moon, the divine feminine)
        //   3, 7 → Air    (mind, communication, the Sword suit)
        //   4, 8 → Earth  (body, stability, the Pentacle suit)
        //   9   → Spirit  (Aether — completion, the World card, the divine ALL)
        public static string GetElement(int pyVal) => pyVal switch
        {
            1 or 5 => "🔥 Fire",
            2 or 6 => "💧 Water",
            3 or 7 => "💨 Air",
            4 or 8 => "🌍 Earth",
            9      => "✨ Spirit/Aether",
            _      => "✨ Spirit/Aether"
        };

        // ── PLANETARY RESONANCE (Masonic / Hermetic / Chaldean) ──────────────
        // Freemasonry inherits the Hermetic Seven-Planet system. Each number maps
        // to a classical planet, which governs the energy of that vibration.
        // This is directly encoded in Masonic lodge architecture and ritual.
        public static string GetPlanet(int pyVal) => pyVal switch
        {
            1 => "☉ Sun",
            2 => "☽ Moon",
            3 => "♃ Jupiter",
            4 => "♄ Saturn",
            5 => "☿ Mercury",
            6 => "♀ Venus",
            7 => "♆ Neptune/Uranus",
            8 => "♂ Mars",
            9 => "♇ Pluto/All",
            _ => "✧ Unknown"
        };

        // ── MASONIC SACRED MEANING ────────────────────────────────────────────
        // Per Lodge tradition: numbers embody divine principles. The Three Great
        // Lights, Five Points of Fellowship, Seven Liberal Arts and Sciences,
        // and Nine degrees of Royal Arch all reflect this numerological framework.
        public static string GetMasonicMeaning(int pyVal) => pyVal switch
        {
            1 => "Unity with the Grand Architect; the Blazing Star, the singular source",
            2 => "The Two Pillars (Jachin & Boaz); duality guarding the threshold",
            3 => "The Three Great Lights: Sacred Law, Square, Compasses; perfect harmony",
            4 => "The Four Cardinal Virtues: Temperance, Fortitude, Prudence, Justice",
            5 => "The Five Senses and Five Points of Fellowship; sacred geometry revealed",
            6 => "The Six-pointed Star (Star of David); balance of above and below",
            7 => "The Seven Liberal Arts & Sciences; the seven steps of the winding stair",
            8 => "The double square; perfection, karma, the infinity loop of cosmic law",
            9 => "Completion of the Royal Arch; initiation into the supreme mystery",
            _ => "Mystery beyond the numbered veil"
        };

        // ── WICCAN ELEMENTAL AFFIRMATION (per digit) ─────────────────────────
        // Each digit carries a cast-able intention in Wiccan spellwork.
        // These are the "seed words" a witch would chant for each vibration.
        public static string GetWiccanAffirmation(int pyVal) => pyVal switch
        {
            1 => "I am the spark; the lone candle that ignites the entire circle.",
            2 => "I weave between; I am the silver thread connecting what was and what will be.",
            3 => "Thrice I speak, and the triple goddess hears: Maiden, Mother, Crone.",
            4 => "I root into sacred earth, building the temple stone by stone beneath the oak.",
            5 => "I ride the edge of change; I am the five-pointed star walking the wind.",
            6 => "I tend the hearth; the goddess of love fills this space with golden light.",
            7 => "I descend into the mystery; the veil parts and I see what cannot be unseen.",
            8 => "I invoke the spiral force; power rises, coils, and returns threefold.",
            9 => "The circle closes. I have walked every path. Now I release all — and begin again.",
            _ => "I stand at the crossroads where all worlds meet."
        };

        // ── SACRED GEOMETRY CORRESPONDENCE ───────────────────────────────────
        // Sacred geometry (foundational to both Masonic lodge design and Wiccan
        // ritual circles) maps each number to a specific geometric form.
        // The Vesica Piscis, Pentagram, Seed of Life, and Metatron's Cube are
        // all considered "blueprints of creation" — the language God used to
        // design the universe.
        public static string GetSacredGeomShape(int pyVal) => pyVal switch
        {
            1 => "Point — the unmanifest; the singularity before the first breath",
            2 => "Line / Vesica Piscis — two circles overlapping, birthing all geometry",
            3 => "Triangle / Triquetra — the first stable form; Pythagorean perfection",
            4 => "Square — the foundation; Euclid's 47th theorem, the builder's truth",
            5 => "Pentagram — the Wiccan star; Fibonacci's most visible sacred form",
            6 => "Hexagram / Star of David — the Seal of Solomon, above and below united",
            7 => "Seed of Life — seven interlocking circles, the pattern of creation",
            8 => "Octagram / Double Square — infinity loops, karmic cycles, sacred architecture",
            9 => "Enneagram / Nonagon — completion of the human journey, Metatron's Cube",
            _ => "The infinite spiral — beyond all named forms"
        };

        // ── FULL PER-LETTER ANALYSIS ──────────────────────────────────────────
        // This is the CORE of the sacred analysis. For each letter we compute:
        //   - Its Pythagorean value
        //   - The Fibonacci number corresponding to its POSITION in the word
        //     (so the 1st letter maps to F(1)=1, 2nd to F(2)=1, 3rd to F(3)=2, etc.)
        //     This makes the "spiral weight" of a word dependent on which letters
        //     fall at Fibonacci-heavy positions (mid-word = highest spiral intensity)
        //   - Phi weight = value × φ (how "golden" this letter's energy is)
        //   - Elemental, planetary, and Wiccan correspondences
        public static List<LetterAnalysis> AnalyzeLetters(string word)
        {
            var result = new List<LetterAnalysis>();
            string clean = new string(word.Where(char.IsLetter).ToArray());

            for (int i = 0; i < clean.Length; i++)
            {
                char c = clean[i];
                int pyVal = PythagoreanValue(c);
                int fibIdx = Math.Min(i, Fibonacci.Length - 1);
                long fibNum = Fibonacci[fibIdx];
                double phiWeight = Math.Round(pyVal * Phi, 4);

                result.Add(new LetterAnalysis(
                    Letter: c,
                    Position: i + 1,
                    PythagoreanValue: pyVal,
                    FibonacciAtPosition: fibNum,
                    PhiWeight: phiWeight,
                    Element: GetElement(pyVal),
                    Planet: GetPlanet(pyVal),
                    MasonicMeaning: GetMasonicMeaning(pyVal),
                    WiccanAffirmation: GetWiccanAffirmation(pyVal)
                ));
            }
            return result;
        }

        // ── FULL WORD ANALYSIS ────────────────────────────────────────────────
        public static WordAnalysis AnalyzeWord(string word)
        {
            var letters = AnalyzeLetters(word);
            if (letters.Count == 0)
            {
                return new WordAnalysis(word, letters, 0, 0, 0, false,
                    "🌀 Void", "silence", "The Void — beyond all geometry");
            }

            // Pythagorean root of entire word (sum all letter values, reduce)
            int totalPyth = letters.Sum(l => l.PythagoreanValue);
            int root = Reduce(totalPyth);

            // Spiral weight = sum of (letter Pythagorean value × Fibonacci at that position)
            // This weights letters at high-Fibonacci positions (later in word) more heavily,
            // reflecting the outward expansion of the sacred spiral.
            long spiralWeight = letters.Sum(l => (long)l.PythagoreanValue * l.FibonacciAtPosition);

            // φ-resonance: ratio of unique consonants to vowels, compared to φ
            int vowels = letters.Count(l => "aeiouAEIOU".Contains(l.Letter));
            int consonants = letters.Count - vowels;
            double ratio = consonants > 0 ? (double)letters.Count / Math.Max(1, vowels) : 1.0;
            double phiResonance = Math.Round(Math.Abs(ratio - Phi), 4);
            bool isPhiAligned = phiResonance < 0.18;

            // Dominant element = most common elemental value among letters
            string dominantElement = letters
                .GroupBy(l => GetElement(l.PythagoreanValue))
                .OrderByDescending(g => g.Count())
                .First().Key;

            return new WordAnalysis(
                Word: word,
                Letters: letters,
                PythagoreanRoot: root,
                SpiralWeight: spiralWeight,
                PhiResonance: phiResonance,
                IsPhiAligned: isPhiAligned,
                ElementalTone: dominantElement,
                NarrativeTone: GetNarrativeTone(root),
                SacredGeomNote: GetSacredGeomShape(root)
            );
        }

        // ── NARRATIVE TONE (for story weaving) ───────────────────────────────
        public static string GetNarrativeTone(int root) => root switch
        {
            1 => "independence, singular force, the lone pioneer",
            2 => "duality, hidden partnership, the mirror and the shadow",
            3 => "wild creativity, the triple goddess, words cast as spells",
            4 => "ancient foundations, stone temples and sacred groves",
            5 => "restless change, the traveler at the crossroads",
            6 => "nurturing love, the chalice overflowing, divine responsibility",
            7 => "deep mystery, the veil between worlds, the hermit's lantern",
            8 => "ascending power, the spiral tightening, karma closing loops",
            9 => "completion and surrender, the final exhale before rebirth",
            _ => "the unnamed vibration"
        };

        // ── NEAREST FIBONACCI ─────────────────────────────────────────────────
        public static int NearestFibonacci(int n)
        {
            int a = 0, b = 1;
            if (n <= 1) return 1;
            while (b < n) { int t = a; a = b; b = t + b; }
            return Math.Abs(n - a) <= Math.Abs(b - n) ? a : b;
        }

        // ── FIBONACCI NARRATIVE MEANING ───────────────────────────────────────
        // As the spiral expands outward from F(1) to F(34+), the intensity grows.
        // Early = seeds; mid = conflicts; high = cosmic destiny events.
        public static string GetFibonacciMeaning(long fibValue) => fibValue switch
        {
            1    => "A seed of pure potential — the first breath of the spell.",
            2    => "The sacred duality stirs; two forces feel each other across the veil.",
            3    => "The triad crystallizes — the first sacred triangle is drawn in light.",
            5    => "The pentagram activates; Fibonacci and the Wiccan star become one.",
            8    => "The spiral tightens; a turning point of weight and consequence.",
            13   => "The Fibonacci spiral breaches the threshold of mortal knowing.",
            21   => "A profound cosmic confrontation — the climax of the sacred sequence.",
            34   => "A destiny event of transformative magnitude resonates outward.",
            55   => "Mythic alignment — this moment echoes into every future cycle.",
            89   => "The spiral reaches its limit — a singularity of sacred meaning.",
            _    => $"Position on the infinite spiral: F={fibValue} — resonance uncharted."
        };

        // Legacy simple phi deviation (used in TarotEngine vibration collapse)
        public static double CalculatePhiResonance(string word)
        {
            return AnalyzeWord(word).PhiResonance;
        }

        public static int CalculatePythagoreanValue(string word)
        {
            return Reduce(word.Where(char.IsLetter).Sum(c => PythagoreanValue(c)));
        }
    }
}
