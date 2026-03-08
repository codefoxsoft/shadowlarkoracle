using System;
using System.Collections.Generic;

namespace ShadowLarkMythos
{
    public class TarotResult
    {
        public int Number { get; set; }
        public string CardName { get; set; } = string.Empty;
        public string ArchetypeMeaning { get; set; } = string.Empty;
        public string Verdict { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
    }

    public static class TarotEngine
    {
        public static TarotResult CollapseVibration(string[] anagramSequence)
        {
            int totalPythagorean = 0;
            int totalFibonacci = 0;
            double totalPhiResonance = 0;

            foreach (var word in anagramSequence)
            {
                int p = NumerologyEngine.CalculatePythagoreanValue(word);
                totalPythagorean += p;
                totalFibonacci += NumerologyEngine.NearestFibonacci(p);
                totalPhiResonance += NumerologyEngine.CalculatePhiResonance(word);
            }

            // A mystical hash mapping mathematically to the 22 Major Arcana.
            // Using a mix of Pythagorean sum and Fibonacci sequence leaps, modulated by Phi.
            long baseVibration = totalPythagorean * totalFibonacci + (long)(totalPhiResonance * 100);

            // True divination requires the exact moment in time to influence the cosmic thread.
            // "Hit with the random seeds of phi and fibonacci" — we use the current tick.
            long timeSeed = DateTime.UtcNow.Ticks % 10000;
            
            // THE GOD NUMBERS: The Golden Angle (137.5°) and the 47th Problem of Euclid.
            // We scale the temporal seed by the Golden Angle to spiral the temporal energy.
            double goldenAngleSeed = timeSeed * 137.5;
            
            Random prng = new Random((int)(baseVibration + goldenAngleSeed));
            
            // Random leap guided by Fibonacci and constrained by the 47th Problem (Euclid).
            long fibLeap = NumerologyEngine.NearestFibonacci(prng.Next(1, 144));
            long seed = (baseVibration * fibLeap) + prng.Next(1, 1000) + 47;
            
            if (seed < 0) seed = Math.Abs(seed);
            
            // Modulo 22 anchors it into the Major Arcana.
            int cardIndex = (int)(seed % 22);

            var result = GetCard(cardIndex);
            
            // Build the dynamic explanation combining the sequence energy
            result.Explanation = $"The sequence vibrates with a Pythagorean weight of {totalPythagorean} and a Fibonacci expansion of {totalFibonacci}. " +
                                 $"Modulated by a Golden Ratio resistance of {totalPhiResonance:F2} and propelled by the Golden Angle (137.5°), " +
                                 $"the mathematical energy collapses into {result.Number}: {result.CardName}. " +
                                 $"This card channels {result.ArchetypeMeaning.ToLower()}, pulling the narrative thread toward a decisive '{result.Verdict}'.";

            return result;
        }

        private static TarotResult GetCard(int index)
        {
            return index switch
            {
                0 => new TarotResult { Number = 0, CardName = "The Fool", ArchetypeMeaning = "New beginnings, risk, and openness", Verdict = "Maybe" },
                1 => new TarotResult { Number = 1, CardName = "The Magician", ArchetypeMeaning = "Willpower, manifestation, and skill", Verdict = "Yes" },
                2 => new TarotResult { Number = 2, CardName = "The High Priestess", ArchetypeMeaning = "Intuition, secrets, and hidden factors", Verdict = "Maybe / Conditional" },
                3 => new TarotResult { Number = 3, CardName = "The Empress", ArchetypeMeaning = "Creation, abundance, and nurturing", Verdict = "Yes" },
                4 => new TarotResult { Number = 4, CardName = "The Emperor", ArchetypeMeaning = "Structure, authority, and stability", Verdict = "Yes" },
                5 => new TarotResult { Number = 5, CardName = "The Hierophant", ArchetypeMeaning = "Tradition, guidance, and conformity", Verdict = "Maybe" },
                6 => new TarotResult { Number = 6, CardName = "The Lovers", ArchetypeMeaning = "Union, alignment, and meaningful choices", Verdict = "Yes" },
                7 => new TarotResult { Number = 7, CardName = "The Chariot", ArchetypeMeaning = "Determination, control, and victory", Verdict = "Yes" },
                8 => new TarotResult { Number = 8, CardName = "Strength", ArchetypeMeaning = "Courage, resilience, and inner power", Verdict = "Yes" },
                9 => new TarotResult { Number = 9, CardName = "The Hermit", ArchetypeMeaning = "Introspection, withdrawal, and caution", Verdict = "No" },
                10 => new TarotResult { Number = 10, CardName = "Wheel of Fortune", ArchetypeMeaning = "Cycles, fate, and change", Verdict = "Maybe / Unstable Yes" },
                11 => new TarotResult { Number = 11, CardName = "Justice", ArchetypeMeaning = "Truth, fairness, and consequences", Verdict = "Conditional Yes" },
                12 => new TarotResult { Number = 12, CardName = "The Hanged Man", ArchetypeMeaning = "Surrender, pause, and perspective", Verdict = "Maybe / Not Yet" },
                13 => new TarotResult { Number = 13, CardName = "Death", ArchetypeMeaning = "Transformation, endings, and rebirth", Verdict = "No to the old, Yes to the new" },
                14 => new TarotResult { Number = 14, CardName = "Temperance", ArchetypeMeaning = "Balance, patience, and moderation", Verdict = "Maybe" },
                15 => new TarotResult { Number = 15, CardName = "The Devil", ArchetypeMeaning = "Attachment, temptation, and limitation", Verdict = "No" },
                16 => new TarotResult { Number = 16, CardName = "The Tower", ArchetypeMeaning = "Upheaval, collapse, and sudden change", Verdict = "Strong No" },
                17 => new TarotResult { Number = 17, CardName = "The Star", ArchetypeMeaning = "Hope, clarity, and renewal", Verdict = "Strong Yes" },
                18 => new TarotResult { Number = 18, CardName = "The Moon", ArchetypeMeaning = "Illusion, confusion, and uncertainty", Verdict = "Maybe / No" },
                19 => new TarotResult { Number = 19, CardName = "The Sun", ArchetypeMeaning = "Joy, success, and vitality", Verdict = "Strong Yes" },
                20 => new TarotResult { Number = 20, CardName = "Judgment", ArchetypeMeaning = "Awakening, reckoning, and decisive change", Verdict = "Yes with consequences" },
                21 => new TarotResult { Number = 21, CardName = "The World", ArchetypeMeaning = "Completion, fulfillment, and mastery", Verdict = "Strong Yes" },
                _ => new TarotResult { Number = 0, CardName = "The Fool", ArchetypeMeaning = "Unknown chaotic potential", Verdict = "Unknown" }
            };
        }
    }
}
