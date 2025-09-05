using System.Net.Http.Json;
using WeatherApp.Models;
using System.Text.Json;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey = "8751b34b2178f0e9959cc06cdc87660f"; // Replace with your OpenWeather API key

        public WeatherService(HttpClient http)
        {
            _http = http;
        }

        public async Task<GeoResponse?> GetCoordinates(string city, string state, string country)
        {
            string url = $"https://api.openweathermap.org/geo/1.0/direct?q={city},{state},{country}&limit=1&appid={_apiKey}";
            var result = await _http.GetFromJsonAsync<List<GeoResponse>>(url);
            Console.WriteLine(JsonSerializer.Serialize(result));
            return result?.FirstOrDefault();
        }

        public async Task<WeatherResponse?> GetWeather(double lat, double lon)
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&units=metric&appid={_apiKey}";
            return await _http.GetFromJsonAsync<WeatherResponse>(url);
        }
    }
}
