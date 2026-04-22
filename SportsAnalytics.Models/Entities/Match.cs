using System;

namespace SportsAnalytics.Models.Entities
{
    public class Match
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public int Score { get; set; }
        public int OpponentScore { get; set; }
        public DateTime Date { get; set; }

        // Navigation property
        public Team Team { get; set; }
    }
}
