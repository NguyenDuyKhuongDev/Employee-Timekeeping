using EmpManager.MongoDB.model;
using Microsoft.AspNetCore.Mvc;
using System.Configuration;
using System.Text.Json;

namespace FinalPRN221.UnSplash
{
    public interface IUnSplashService
    {
        public Task<List<string>> SearchPhoto(string query, int page = 1, int per_Page = 10, string orientationOption = "landscape");

        public Task<List<string>> SearchAvatarsAsync();
    }
    public class UnSplashService : IUnSplashService
    {
        private readonly HttpClient _client;
        private readonly string _accessKey;
     
        public UnSplashService(HttpClient client, IConfiguration configuration)
        {
            _client = client;
            _accessKey = configuration["Unsplash:AccessKey"];
        }

        public Task<List<string>> SearchAvatarsAsync()
        {
            return SearchPhoto(query: "purtrait profile avatar", orientationOption: "portrait");
        }

        public async Task<List<string>> SearchPhoto(string query, int page = 1, int per_Page = 10, string orientationOption = "landscape")
        {
            var url = $"https://api.unsplash.com/search/photos?page={page}&per_page={per_Page}&query={query}&orientation={orientationOption}&client_id={_accessKey}";
            string key= _accessKey;
            var response = await _client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                using var jsonResult = await JsonDocument.ParseAsync(stream);
                if (jsonResult.RootElement.TryGetProperty("results", out var results) && results.ValueKind == JsonValueKind.Array)
                {
                    return results.EnumerateArray()
                                     .Select(result => result.TryGetProperty("urls", out var urls)
                                     && urls.TryGetProperty("small", out var small)
                                     && (small.ValueKind == JsonValueKind.String)
                                      ? small.GetString()?.ToString() : null)
                                     .Where(url => url != null)
                                     .ToList();
                }
            }
            return new List<string>();
        }

    }
}




