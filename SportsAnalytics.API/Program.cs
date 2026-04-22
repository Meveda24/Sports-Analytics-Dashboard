using Microsoft.EntityFrameworkCore;
using SportsAnalytics.Data.Context;
using SportsAnalytics.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Eklenen kısımlar:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=sports.db"));

builder.Services.AddScoped<TeamService>();

// External API Entegrasyonu (Senior Pattern: HttpClientFactory)
builder.Services.AddHttpClient<ExternalApiService>();
builder.Services.AddHttpClient<AiService>();
builder.Services.AddScoped<DataSyncService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || true) 
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// ADIM 2: Test verisi ekle (yoksa grafik boş kalır)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Veritabanının oluşturulduğundan emin ol (EF SDK yoksa manuel oluşturmak için)
    context.Database.EnsureCreated();

    if (!context.Matches.Any())
    {
        context.Matches.AddRange(
            new SportsAnalytics.Models.Entities.Match { TeamId = 1, Score = 20, OpponentScore = 15, Date = DateTime.Now.AddDays(-1) },
            new SportsAnalytics.Models.Entities.Match { TeamId = 1, Score = 18, OpponentScore = 22, Date = DateTime.Now.AddDays(-2) },
            new SportsAnalytics.Models.Entities.Match { TeamId = 1, Score = 25, OpponentScore = 10, Date = DateTime.Now.AddDays(-3) },
            new SportsAnalytics.Models.Entities.Match { TeamId = 1, Score = 30, OpponentScore = 28, Date = DateTime.Now.AddDays(-4) },
            new SportsAnalytics.Models.Entities.Match { TeamId = 1, Score = 15, OpponentScore = 20, Date = DateTime.Now.AddDays(-5) }
        );

        context.SaveChanges();
    }
}

app.Run();
