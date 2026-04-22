using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SportsAnalytics.Models.DTOs;

namespace SportsAnalytics.Core.Services
{
    public class AiService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public AiService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["OpenAI:ApiKey"];
        }

        public async Task<string> GetTeamAnalysisAsync(TeamDto team, List<int> scores, double powerScore)
        {
            if (string.IsNullOrEmpty(_apiKey)) return "AI Key eksik. Lütfen yapılandırmayı kontrol edin.";

            var prompt = $@"
            Sen profesyonel bir futbol analisti ve stratejistisin. Aşağıdaki verilere dayanarak kısa, etkileyici ve profesyonel bir takım analizi yap.
            
            Takım: {team.Name}
            Kazanma Oranı: %{team.WinRate * 100:F1}
            Güç Skoru (Opta Benzeri): {powerScore}
            Son 5 Maçın Skorları: {string.Join(", ", scores)}

            Analizin 3-4 cümleyi geçmesin. Teknik bir dil kullan ama taraftarların da anlayacağı heyecanda olsun.";

            var request = new
            {
                model = "gpt-4o-mini", // Veya gpt-4o-mini
                messages = new[]
                {
                    new { role = "system", content = "Sen bir spor analisti asistanısın." },
                    new { role = "user", content = prompt }
                },
                max_tokens = 150
            };

            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);

            try
            {
                var response = await _http.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", request);
                var result = await response.Content.ReadFromJsonAsync<OpenAiResponse>();
                return result?.Choices?[0]?.Message?.Content?.Trim() ?? "Analiz oluşturulamadı.";
            }
            catch (System.Exception ex)
            {
                return $"AI Analiz Hatası: {ex.Message}";
            }
        }
    }

    public class OpenAiResponse
    {
        public List<Choice> Choices { get; set; }
    }

    public class Choice
    {
        public Message Message { get; set; }
    }

    public class Message
    {
        public string Content { get; set; }
    }
}
