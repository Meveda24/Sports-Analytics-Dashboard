using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SportsAnalytics.Models.DTOs;

namespace SportsAnalytics.Core.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public ExternalApiService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;

            var apiKey = _config["ApiSports:ApiKey"];
            var apiHost = _config["ApiSports:ApiHost"];

            _http.DefaultRequestHeaders.Add("X-RapidAPI-Key", apiKey);
            _http.DefaultRequestHeaders.Add("X-RapidAPI-Host", apiHost);
        }

        public async Task<string> GetMatchesRawAsync()
        {
            var response = await _http.GetAsync("https://free-api-live-football-data.p.rapidapi.com/football/matches");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<ExternalMatchResponse> GetMatchesAsync()
        {
            var response = await _http.GetFromJsonAsync<ExternalMatchResponse>("https://free-api-live-football-data.p.rapidapi.com/football/matches");
            return response;
        }
    }
}
