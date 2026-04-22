using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SportsAnalytics.Models.DTOs;

namespace SportsAnalytics.MAUI.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "http://localhost:5065";

        public ApiService()
        {
            _http = new HttpClient();
            _http.BaseAddress = new System.Uri(BaseUrl);
        }

        public async Task<List<TeamDto>> GetTeams()
        {
            var response = await _http.GetFromJsonAsync<List<TeamDto>>("/api/team");
            return response ?? new List<TeamDto>();
        }

        public async Task<TeamDto> GetBestTeam()
        {
            try
            {
                var response = await _http.GetFromJsonAsync<TeamDto>("/api/team/best");
                return response;
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<int>> GetLast5Matches(int teamId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<List<int>>($"/api/team/{teamId}/last5");
                return response ?? new List<int>();
            }
            catch
            {
                return new List<int>();
            }
        }

        public async Task<string> GetFormStatus(int teamId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<FormStatusResponse>($"/api/team/{teamId}/form");
                return response?.FormStatus ?? "Veri yok";
            }
            catch { return "Veri yok"; }
        }

        public async Task<TeamDto> GetMostStableTeam()
        {
            try
            {
                return await _http.GetFromJsonAsync<TeamDto>("/api/team/stable");
            }
            catch { return null; }
        }

        public async Task<AnalyticsDto> GetAnalytics(int teamId)
        {
            try
            {
                return await _http.GetFromJsonAsync<AnalyticsDto>($"/api/team/{teamId}/analytics");
            }
            catch { return null; }
        }

        public async Task<string> GetAiComment(int teamId)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<AiCommentResponse>($"/api/team/{teamId}/ai-comment");
                return response?.Comment ?? "AI Analizi şu an mevcut değil.";
            }
            catch { return "AI Analizi alınırken bir hata oluştu."; }
        }
    }

    public class FormStatusResponse
    {
        public string FormStatus { get; set; }
    }

    public class AiCommentResponse
    {
        public string Comment { get; set; }
    }
}
