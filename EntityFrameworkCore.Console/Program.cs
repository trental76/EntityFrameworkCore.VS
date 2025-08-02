using EntityFrameworkCore.Data;
using EntityFrameworkCore.Domain;
using Microsoft.EntityFrameworkCore;

using var context = new FootballLeageDbContext();

// await CreateMatch();

var coach = new Coach { Name = "Jose Mourinho" };
var team = new Team { Name = "Chelsea", Coach = coach };
await context.Teams.AddAsync(team);
await context.SaveChangesAsync();

// await GetAllTeamsAsync();
await GetTeamById(1);

async Task GetAllTeamsAsync()
{
    var teams = await context.Teams.OrderBy(x => x.Name).ToListAsync();

    teams.ForEach(x => Console.WriteLine(x.Name));
}

async Task GetTeamById(int id)
{
    var team = await context.Teams.SingleAsync(x => x.Id == id);

    Console.WriteLine(team.Name);
}

async Task CreateMatch()
{
    var match = new Match
    {
        HomeTeamId = 1,
        AwayTeamId = 2,
        CreatedDate = new DateTime(2025, 1, 25),
        MatchDate = new DateTime(2025, 2, 10),
        TicketPrice = 25.50m,
    };

    await context.Matches.AddAsync(match);
    await context.SaveChangesAsync();
}