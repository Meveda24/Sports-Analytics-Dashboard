namespace SportsAnalytics.Core.Services
{
    public class AnalyticsService
    {
        public double CalculateWinRate(int wins, int totalMatches)
        {
            if (totalMatches == 0) return 0;
            return ((double)wins / totalMatches) * 100;
        }

        public double CalculateAverageScore(int totalScore, int totalMatches)
        {
            if (totalMatches == 0) return 0;
            return (double)totalScore / totalMatches;
        }
    }
}
