using System.Net.Http;
using System.Text.Json;
using finalprojectC_.models;

namespace finalprojectC_.Services
{
    public class ITunesService
    {
        private readonly HttpClient client = new HttpClient();

        public async Task<ITunesSong?> SearchSongAsync(string query, CancellationToken token)
        {
            string url = $"https://itunes.apple.com/search?term={Uri.EscapeDataString(query)}&limit=1";

            var response = await client.GetAsync(url, token);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(token);

            var data = JsonSerializer.Deserialize<ITunesResponse>(json);

            return data?.results?.FirstOrDefault();
        }
    }
}
