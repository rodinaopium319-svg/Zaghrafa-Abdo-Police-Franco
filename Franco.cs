using System.Collections.Generic;
using System.Text;

namespace AbDoFranco
{
    public static class Franco
    {
        private static readonly Dictionary<string, string> Words = new Dictionary<string, string>
        {
            {"بحبك","ba7bk"},{"انا","ana"},{"أنا","ana"},{"انت","enta"},{"أنت","enta"},{"انتي","enti"},{"أنتي","enti"},
            {"ازيك","ezayak"},{"إزيك","ezayak"},{"ازاي","ezay"},{"إزاي","ezay"},{"ايه","eh"},{"إيه","eh"},{"ده","da"},{"دي","di"},{"دول","dol"},
            {"مش","mesh"},{"لا","la"},{"اه","aah"},{"آه","aah"},{"ايوه","aywa"},{"أيوه","aywa"},{"تمام","tamam"},
            {"عامل","3amel"},{"عاملة","3amla"},{"عامله","3amla"},{"اخبارك","akhbarak"},{"أخبارك","akhbarak"},
            {"شكرا","shokran"},{"شكراً","shokran"},{"عايز","3ayez"},{"عايزة","3ayza"},{"عايزه","3ayza"},
            {"وحشتني","wa7shteny"},{"وحشتيني","wa7shteeny"},{"يا","ya"},{"صباح","sabah"},{"الخير","el5eer"},
            {"مساء","masa2"},{"اخويا","akhoya"},{"أخويا","akhoya"},{"صغير","so8ayar"},{"كده","keda"},{"طب","tab"},
            {"حبيبي","7abeby"},{"حبيبتي","7abebty"},{"يعني","ya3ny"},{"بس","bas"},{"فين","fen"},{"امتى","emta"},{"إمتى","emta"},
            {"ليه","leh"},{"مين","meen"},{"عشان","3ashan"},{"لسه","lessa"},{"دلوقتي","delwa2ty"},{"النهاردة","elnaharda"},
            {"النهارده","elnaharda"},{"الحمد","el7amd"},{"لله","lellah"},{"الله","allah"},{"محمد","mohamed"},{"عبدالله","abdalla"},
            {"عبدو","abdo"},{"بوليس","police"},{"تونزي","tonzy"},{"يحيى","yahya"},{"في","fe"},{"من","men"},{"على","3ala"},{"علي","3ala"},
            {"مع","ma3"},{"هو","howa"},{"هي","heya"},{"احنا","e7na"},{"إحنا","e7na"},{"كل","kol"},{"سنة","sana"},{"عام","3am"},
            {"صاحبي","sa7by"},{"اخي","akhy"},{"أخي","akhy"},{"يلا","yalla"},{"ماشي","mashy"},{"طيب","tayeb"},{"كويس","kwayes"},
            {"حاضر","7aadr"},{"اوي","awy"},{"أوي","awy"},{"قوي","awy"},{"جدا","gedan"},{"جداً","gedan"},{"بجد","begad"},{"والله","wallahi"}
        };

        public const string VowelLetters = "اآأإىةوي";
        public const string AllLetters = "اأإآءؤئىةبتثجحخدذرزسشصضطظعغفقكلمنهوي";

        public static bool SmartVowels = true;
        public static bool AutoA = true;
        public static bool UseDictionary = true;
        public static bool SmartFranco = true;
        public static bool Enabled = true;
        public static bool StartWithWindows = false;

        public static readonly Dictionary<char, string> Defaults = new Dictionary<char, string>
        {
            {'ا',"a"},{'أ',"a"},{'إ',"e"},{'آ',"a"},{'ء',"2"},{'ؤ',"2"},{'ئ',"2"},{'ى',"a"},{'ة',"a"},
            {'ب',"b"},{'ت',"t"},{'ث',"s"},{'ج',"g"},{'ح',"7"},{'خ',"5"},{'د',"d"},{'ذ',"z"},{'ر',"r"},{'ز',"z"},
            {'س',"s"},{'ش',"sh"},{'ص',"9"},{'ض',"d"},{'ط',"6"},{'ظ',"z"},{'ع',"3"},{'غ',"8"},{'ف',"f"},{'ق',"2"},
            {'ك',"k"},{'ل',"l"},{'م',"m"},{'ن',"n"},{'ه',"h"},{'و',"w"},{'ي',"y"}
        };

        public static Dictionary<char, string> Map = new Dictionary<char, string>(Defaults);

        private static string SettingsPath
        {
            get
            {
                string dir = System.IO.Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "AbDoFranco");
                System.IO.Directory.CreateDirectory(dir);
                return System.IO.Path.Combine(dir, "settings.json");
            }
        }

        private class SettingsData
        {
            public bool Enabled { get; set; }
            public bool StartWithWindows { get; set; }
            public bool SmartVowels { get; set; }
            public bool AutoA { get; set; }
            public bool UseDictionary { get; set; }
            public bool SmartFranco { get; set; }
            public Dictionary<string, string> Map { get; set; }
        }

        public static void Save()
        {
            try
            {
                SettingsData d = new SettingsData();
                d.Enabled = Enabled; d.StartWithWindows = StartWithWindows; d.SmartVowels = SmartVowels;
                d.AutoA = AutoA; d.UseDictionary = UseDictionary; d.SmartFranco = SmartFranco;
                d.Map = new Dictionary<string, string>();
                foreach (var kv in Map) d.Map[kv.Key.ToString()] = kv.Value;
                System.IO.File.WriteAllText(SettingsPath, System.Text.Json.JsonSerializer.Serialize(d));
            }
            catch { }
        }

        public static void Load()
        {
            try
            {
                if (!System.IO.File.Exists(SettingsPath)) return;
                SettingsData d = System.Text.Json.JsonSerializer.Deserialize<SettingsData>(System.IO.File.ReadAllText(SettingsPath));
                if (d == null) return;
                Enabled = d.Enabled; StartWithWindows = d.StartWithWindows; SmartVowels = d.SmartVowels;
                AutoA = d.AutoA; UseDictionary = d.UseDictionary; SmartFranco = d.SmartFranco;
                if (d.Map != null)
                    foreach (var kv in d.Map)
                        if (kv.Key.Length == 1 && Map.ContainsKey(kv.Key[0])) Map[kv.Key[0]] = kv.Value ?? "";
            }
            catch { }
        }

        public static void ResetMap()
        {
            Map = new Dictionary<char, string>(Defaults);
        }

        private static string MapConsonant(char c)
        {
            if (VowelLetters.IndexOf(c) >= 0) return null;
            string v;
            if (Map.TryGetValue(c, out v)) return v;
            switch (c)
            {
                case 'پ': return "b";
                case 'چ': return "ch";
                case 'ڤ': return "v";
                case 'گ': return "g";
                default: return null;
            }
        }

        private static bool IsMark(char c)
        {
            return (c >= '\u064B' && c <= '\u065F') || c == '\u0640' || c == '\u0670';
        }

        public static string ConvertWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return word;
            if (!SmartFranco)
            {
                // generic mode: every letter is replaced by whatever the user typed for it (any text)
                StringBuilder g = new StringBuilder();
                foreach (char c in word)
                {
                    string r;
                    if (Map.TryGetValue(c, out r)) g.Append(r); else g.Append(c);
                }
                return g.ToString();
            }
            StringBuilder clean = new StringBuilder();
            foreach (char c in word) if (!IsMark(c)) clean.Append(c);
            string w = clean.ToString();
            if (w.Length == 0) return word;

            string hit;
            if (UseDictionary && Words.TryGetValue(w, out hit)) return hit;

            if (w.Length > 3 && w.StartsWith("ال"))
                return "el" + ConvertWord(w.Substring(2));

            // prefix: ب / ه / ح before a known word (bet7ebb etc) is left to rules
            List<string> parts = new List<string>();
            List<bool> isCons = new List<bool>();
            int n = w.Length;
            for (int i = 0; i < n; i++)
            {
                char c = w[i];
                string cons = MapConsonant(c);
                bool prevCons = i > 0 && isCons.Count > 0 && isCons[isCons.Count - 1];
                bool nextCons = i + 1 < n && (MapConsonant(w[i + 1]) != null);
                bool atEnd = i == n - 1;
                if (cons != null)
                {
                    parts.Add(cons); isCons.Add(true);
                }
                else if (c == 'ا' || c == 'آ' || c == 'ى' || c == 'ة')
                {
                    parts.Add(Map[c]); isCons.Add(false);
                }
                else if (c == 'أ' || c == 'إ')
                {
                    if (i == 0) { parts.Add(Map[c]); isCons.Add(false); }
                    else { parts.Add(Map['ء']); isCons.Add(true); }
                }
                else if (c == 'و')
                {
                    if (SmartVowels && i > 0 && prevCons && (atEnd || nextCons)) { parts.Add("o"); isCons.Add(false); }
                    else { parts.Add(Map[c]); isCons.Add(true); }
                }
                else if (c == 'ي')
                {
                    if (SmartVowels && i > 0 && prevCons && (atEnd || nextCons)) { parts.Add("i"); isCons.Add(false); }
                    else { parts.Add(Map[c]); isCons.Add(true); }
                }
                else
                {
                    parts.Add(c.ToString()); isCons.Add(false);
                }
            }

            bool anyVowel = false;
            foreach (bool b in isCons) if (!b) { anyVowel = true; break; }

            StringBuilder sb = new StringBuilder();
            int consIndex = 0;
            int consCount = 0;
            foreach (bool b in isCons) if (b) consCount++;
            for (int i = 0; i < parts.Count; i++)
            {
                sb.Append(parts[i]);
                if (AutoA && !anyVowel && isCons[i])
                {
                    if (consCount >= 2 && consIndex == 0) sb.Append('a');
                    else if (consCount >= 5 && consIndex == 2) sb.Append('a');
                    consIndex++;
                }
            }
            return sb.ToString();
        }

        public static string ConvertPunct(char c)
        {
            switch (c)
            {
                case '،': return ",";
                case '؟': return "?";
                case '؛': return ";";
                default: return c.ToString();
            }
        }
    }
}
