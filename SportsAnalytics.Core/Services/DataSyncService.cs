using System;
using System.Linq;
using System.Threading.Tasks;
using SportsAnalytics.Data.Context;
using SportsAnalytics.Models.Entities;

namespace SportsAnalytics.Core.Services
{
    public class DataSyncService
    {
        private readonly AppDbContext _context;
        private readonly ExternalApiService _externalApi;

        public DataSyncService(AppDbContext context, ExternalApiService externalApi)
        {
            _context = context;
            _externalApi = externalApi;
        }

        public async Task<int> SyncMatchesAsync()
        {
            var externalData = await _externalApi.GetMatchesAsync();
            if (externalData?.Response?.Matches == null) return 0;

            int syncCount = 0;

            foreach (var extMatch in externalData.Response.Matches)
            {
                // 1. Ev Sahibi Takımı Kontrol Et/Oluştur
                var homeTeam = EnsureTeam(extMatch.Home.Name);
                
                // 2. Deplasman Takımını Kontrol Et/Oluştur
                var awayTeam = EnsureTeam(extMatch.Away.Name);

                // 3. Maçı Kaydet (Eğer aynı ID ile maç yoksa - Basit mükerrer kontrolü)
                // Not: Match entity'mize ExternalId eklememiştik, şimdilik sadece kaydediyoruz.
                var match = new Match
                {
                    TeamId = homeTeam.Id,
                    Score = extMatch.Home.Score,
                    OpponentScore = extMatch.Away.Score,
                    Date = DateTime.TryParse(extMatch.Time, out var dt) ? dt : DateTime.Now
                };

                _context.Matches.Add(match);
                
                // Takım istatistiklerini güncelle (Basit mantık)
                if (extMatch.Home.Score > extMatch.Away.Score)
                {
                    homeTeam.Wins++;
                    awayTeam.Losses++;
                }
                else if (extMatch.Away.Score > extMatch.Home.Score)
                {
                    awayTeam.Wins++;
                    homeTeam.Losses++;
                }

                syncCount++;
            }

            await _context.SaveChangesAsync();
            return syncCount;
        }

        private Team EnsureTeam(string name)
        {
            var team = _context.Teams.FirstOrDefault(t => t.Name == name);
            if (team == null)
            {
                team = new Team { Name = name, Wins = 0, Losses = 0 };
                _context.Teams.Add(team);
                _context.SaveChanges(); // ID almak için
            }
            return team;
        }
    }
}
