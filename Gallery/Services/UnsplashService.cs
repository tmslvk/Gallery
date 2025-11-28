using Gallery.Models;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;

namespace Gallery.Services
{
    public class UnsplashService
    {
        private const string BaseUrl = "https://api.unsplash.com/photos";
        private readonly HttpClient _http;
        private string _apiKey = "";

        public UnsplashService(HttpClient http)
        {
            _http = http;
        }

        public async Task InitializeAsync()
        {
            var settings = await LoadSettingsAsync();
            _apiKey = settings.AccessKey;

            if (string.IsNullOrWhiteSpace(_apiKey))
                throw new InvalidOperationException("Unsplash AccessKey is missing.");

            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Add("Accept-Version", "v1");
            _http.DefaultRequestHeaders.Add("Authorization", $"Client-ID {_apiKey}");
        }

        private async Task<UnsplashSettings> LoadSettingsAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("appsettings.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            Debug.WriteLine("Loaded appsettings.json:");
            Debug.WriteLine(json);

            var settings = JsonSerializer.Deserialize<AppSettings>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (settings?.Unsplash == null)
                throw new InvalidOperationException("Invalid appsettings.json: missing Unsplash section.");

            return settings.Unsplash;
        }

        public async Task<List<UnsplashPhoto>> Get(int page, int count = 30)
        {
            var url = $"{BaseUrl}?page={page}&per_page={count}";

            Debug.WriteLine($"GET {url}");

            var response = await _http.GetAsync(url);
            var raw = await response.Content.ReadAsStringAsync();

            Debug.WriteLine($"Status: {response.StatusCode}");
            Debug.WriteLine(raw);

            response.EnsureSuccessStatusCode();

            var result = JsonSerializer.Deserialize<List<UnsplashPhoto>>(raw,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result ?? new List<UnsplashPhoto>();
        }
    }
}
