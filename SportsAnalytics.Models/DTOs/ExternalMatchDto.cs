using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SportsAnalytics.Models.DTOs
{
    public class ExternalMatchResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("response")]
        public MatchResponseData Response { get; set; }
    }

    public class MatchResponseData
    {
        [JsonPropertyName("matches")]
        public List<ExternalMatchData> Matches { get; set; }
    }

    public class ExternalMatchData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("time")]
        public string Time { get; set; }

        [JsonPropertyName("home")]
        public ExternalTeamDetail Home { get; set; }

        [JsonPropertyName("away")]
        public ExternalTeamDetail Away { get; set; }
    }

    public class ExternalTeamDetail
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("score")]
        public int Score { get; set; }
    }
}
