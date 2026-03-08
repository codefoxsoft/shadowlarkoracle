using System.Collections.Generic;

namespace ShadowLarkMythos
{
    public class TranslationItem
    {
        public string Header { get; set; } = "";
        public List<WordEntry> WordEntries { get; set; } = new List<WordEntry>();
        public string Footer { get; set; } = "";
    }

    public class WordEntry
    {
        public string WordHead { get; set; } = "";
        public string Definition { get; set; } = "";
        public string Symbology { get; set; } = "";
    }
}
