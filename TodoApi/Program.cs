using Microsoft.Data.Sqlite;
using LeaderboardApi.Repositories;
using LeaderboardApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetValue<string>("ConnectionStrings:Default") ?? "Data Source=leaderboard.db";

builder.Services.AddSingleton<ILeaderboardRepository>(sp => new SqliteLeaderboardRepository(connectionString));
builder.Services.AddSingleton<ILeaderboardService>(sp => new LeaderboardService(sp.GetRequiredService<ILeaderboardRepository>()));

var app = builder.Build();

// Initialize DB
var repo = app.Services.GetRequiredService<ILeaderboardRepository>();
repo.InitializeDatabase();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
