using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace WikipediaAutomation.Clients
{
    public class WikipediaApiClient
    {
        private readonly HttpClient httpClient;

        public WikipediaApiClient()
        {
            httpClient = new HttpClient();

            httpClient.DefaultRequestHeaders.Add("User-Agent", 
                "WikipediaAutomationTest/1.0 (https://example.com; contact@example.com)");
        }


        public async Task<string> GetSectionTextAsync(string pageTitle, int section)
        {
            string url = $"https://en.wikipedia.org/w/api.php?action=parse&page={pageTitle}&prop=wikitext&section={section}&format=json";
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string body = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(body);
            string rawText = json["parse"]["wikitext"]["*"].ToString();
            string cleanText = Regex.Replace(rawText, "<ref[\\s\\S]*$", "").Trim();

            return cleanText;
        }
    }
}
