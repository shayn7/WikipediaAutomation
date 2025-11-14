using System.Collections.Generic;

namespace WikipediaAutomation.Utils
{
    public static class WordCounter
    {
        public static int CountUniqueWords(string text)
        {
            var words = text.Split(' ');
            var unique = new HashSet<string>(words);
            return unique.Count;
        }
    }
}
