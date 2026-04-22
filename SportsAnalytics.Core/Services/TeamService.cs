using System.Collections.Generic;
using System.Linq;
using SportsAnalytics.Data.Context;
using SportsAnalytics.Models.DTOs;
using SportsAnalytics.Models.Entities;

namespace SportsAnalytics.Core.Services
{
    public class TeamService
    {
        private readonly AppDbContext _context;

        public TeamService(AppDbContext context)
        {
            _context = context;
        }

        public List<TeamDto> GetTeams()
        {
            return _context.Teams
                .Select(t => new TeamDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Wins = t.Wins,
                    Losses = t.Losses,
                    WinRate = (t.Wins + t.Losses) == 0 ? 0 : (double)t.Wins / (t.Wins + t.Losses)
                })
                .ToList();
        }

        public double GetWinRate(int teamId)
        {
            var team = _context.Teams.FirstOrDefault(t => t.Id == teamId);

            if (team == null || (team.Wins + team.Losses) == 0)
                return 0;

            return (double)team.Wins / (team.Wins + team.Losses);
        }

        public void AddTeam(Team team)
        {
            _context.Teams.Add(team);
            _context.SaveChanges();
        }

        public TeamDto GetBestTeam()
        {
            return _context.Teams
                .OrderByDescending(t => (t.Wins + t.Losses) == 0 ? 0 : (double)t.Wins / (t.Wins + t.Losses))
                .Select(t => new TeamDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Wins = t.Wins,
                    Losses = t.Losses,
                    WinRate = (t.Wins + t.Losses) == 0 ? 0 : (double)t.Wins / (t.Wins + t.Losses)
                })
                .FirstOrDefault();
        }

        public List<int> GetLast5MatchesScores(int teamId)
        {
            return _context.Matches
                .Where(m => m.TeamId == teamId)
                .OrderByDescending(m => m.Date)
                .Take(5)
                .Select(m => m.Score)
                .ToList();
        }

        public void AddMatch(Match match)
        {
            _context.Matches.Add(match);
            _context.SaveChanges();
        }

        public string GetFormStatus(int teamId)
        {
            var scores = _context.Matches
                .Where(m => m.TeamId == teamId)
                .OrderByDescending(m => m.Date)
                .Take(5)
                .Select(m => m.Score)
                .ToList();

            if (!scores.Any()) return "Veri yok";

            var avg = scores.Average();

            if (avg >= 25) return "🔥 Formda";
            if (avg >= 18) return "⚖️ Orta";
            return "❄️ Kötü";
        }

        public TeamDto GetMostStableTeam()
        {
            var teams = _context.Teams.ToList();
            if (!teams.Any()) return null;

            var result = teams
                .Select(t => new
                {
                    Team = t,
                    Variance = CalculateVariance(_context.Matches
                        .Where(m => m.TeamId == t.Id)
                        .Select(m => m.Score)
                        .ToList())
                })
                .OrderBy(x => x.Variance)
                .FirstOrDefault();

            return result != null ? new TeamDto
            {
                Id = result.Team.Id,
                Name = result.Team.Name,
                WinRate = GetWinRate(result.Team.Id)
            } : null;
        }

        private double CalculateVariance(List<int> values)
        {
            if (values == null || values.Count <= 1) return double.MaxValue;
            double avg = values.Average();
            return values.Average(v => Math.Pow(v - avg, 2));
        }
        public string GetAdvancedForm(int teamId)
        {
            var scores = GetLast5MatchesScores(teamId);

            if (scores.Count < 2) return "Yetersiz veri";

            if (scores.Last() > scores.First())
                return "📈 Yükselişte";

            if (scores.Last() < scores.First())
                return "📉 Düşüşte";

            return "⚖️ Stabil";
        }

        public double GetPowerScore(int teamId)
        {
            var team = _context.Teams.FirstOrDefault(t => t.Id == teamId);
            if (team == null || (team.Wins + team.Losses) == 0) return 0;

            var winRate = (double)team.Wins / (team.Wins + team.Losses);

            var matches = _context.Matches.Where(m => m.TeamId == teamId).ToList();
            var avgScore = matches.Any() ? matches.Average(m => m.Score) : 0;

            // Power Score: WinRate %70 + Ort. Skor %30 ağırlıklı.
            // Skor 50 üzerinden normalize edildi (basketbol skorları genelde 100+ olabilir ama futbolsa 5 yetebilir)
            // Genel bir denge için 50'ye bölüyoruz.
            var score = (winRate * 100 * 0.7) + (avgScore * 0.3);
            return Math.Min(100, Math.Round(score, 1));
        }
    }
}
