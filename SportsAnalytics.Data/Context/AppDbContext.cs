using Microsoft.EntityFrameworkCore;
using SportsAnalytics.Models.Entities;

namespace SportsAnalytics.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Match> Matches { get; set; }
    }
}
