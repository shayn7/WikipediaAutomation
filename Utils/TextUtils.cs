using System.Text.RegularExpressions;

namespace WikipediaAutomation.Utils
{
    public static class TextUtils
    {
        public static string Normalize(string text)
        {
            text = text.ToLower();
            text = Regex.Replace(text, @"[^a-z0-9\s]", ""); 
            text = Regex.Replace(text, @"\s+", " "); 
            return text.Trim();
        }
    }
}
