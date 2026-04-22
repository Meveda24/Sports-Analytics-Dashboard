namespace SportsAnalytics.MAUI.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient()
        {
            _httpClient = new HttpClient();
            // Base address can be set here
            // _httpClient.BaseAddress = new Uri("https://localhost:7001/");
        }

        public async Task<string> GetTeamsAsync()
        {
            // API'ye istek atar
            var response = await _httpClient.GetAsync("api/team");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
