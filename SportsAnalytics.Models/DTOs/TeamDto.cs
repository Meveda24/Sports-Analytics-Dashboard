namespace SportsAnalytics.Models.DTOs
{
    public class TeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }

        public double WinRate { get; set; }
    }
}
