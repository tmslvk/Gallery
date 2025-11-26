using Gallery.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace Gallery.Services
{
    public class UnsplashService
    {
        private const string baseUrl = "https://api.unsplash.com/photos";
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public UnsplashService(HttpClient http)
        {
            this._http = http;

            var settings = LoadSettingsAsync().Result;
            _apiKey = settings.AccessKey;
            _http.DefaultRequestHeaders.Add("Authorization", $"Client-ID {_apiKey}");
        }

        private async Task<UnsplashSettings> LoadSettingsAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("appsettings.json");
            var json = await new StreamReader(stream).ReadToEndAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement.GetProperty("Unsplash");

            return new UnsplashSettings
            {
                AccessKey = root.GetProperty("AccessKey").ToString(),
                SecretKey = root.GetProperty("SecretKey").ToString()
            };
        }

        public async Task<List<UnsplashPhoto>> Get(int page, int photosCount = 30)
        {
            var url = $"https://api.unsplash.com/photos?page={page}&per_page={photosCount}";
            return await _http.GetFromJsonAsync<List<UnsplashPhoto>>(url) ?? new List<UnsplashPhoto>();
        }
    }
}
