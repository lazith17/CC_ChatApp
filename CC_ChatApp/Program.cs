using CC_ChatApp.Models;
using CC_ChatApp.Models.Enums;
using CC_ChatApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp",
        builder => builder.WithOrigins("https://localhost:5002") // Your MVC app URL
                         .AllowAnyHeader()
                         .AllowAnyMethod()
                         .AllowCredentials());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add services to the container
builder.Services.AddControllers();

// Initialize teams
var teamA = new Team
{
    Name = "Team A",
    Agents = new List<Agent>
    {
        new() { Name = "Agent A1", Seniority = Seniority.TeamLead },
        new() { Name = "Agent A2", Seniority = Seniority.MidLevel },
        new() { Name = "Agent A3", Seniority = Seniority.MidLevel },
        new() { Name = "Agent A4", Seniority = Seniority.Junior }
    }
};

var teamB = new Team
{
    Name = "Team B",
    Agents = new List<Agent>
    {
        new() { Name = "Agent B1", Seniority = Seniority.Senior },
        new() { Name = "Agent B2", Seniority = Seniority.MidLevel },
        new() { Name = "Agent B3", Seniority = Seniority.Junior },
        new() { Name = "Agent B4", Seniority = Seniority.Junior }
    }
};

var teamC = new Team
{
    Name = "Team C",
    Agents = new List<Agent>
    {
        new() { Name = "Agent C1", Seniority = Seniority.MidLevel },
        new() { Name = "Agent C2", Seniority = Seniority.MidLevel }
    }
};

var overflowTeam = new Team
{
    Name = "Overflow Team",
    IsOverflowTeam = true,
    Agents = Enumerable.Range(1, 6)
        .Select(i => new Agent { Name = $"Overflow Agent {i}", Seniority = Seniority.Junior })
        .ToList()
};

var teams = new List<Team> { teamA, teamB, teamC };

// Register services
builder.Services.AddSingleton(teams);
builder.Services.AddSingleton(overflowTeam);
builder.Services.AddSingleton<ShiftService>();
builder.Services.AddSingleton<AgentService>();
builder.Services.AddSingleton<ChatQueueService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


// Start background services
var shiftService = app.Services.GetRequiredService<ShiftService>();
var agentService = app.Services.GetRequiredService<AgentService>();
var chatQueueService = app.Services.GetRequiredService<ChatQueueService>();

// Start shifts for all agents
foreach (var team in teams.Concat(new[] { overflowTeam }))
{
    foreach (var agent in team.Agents)
    {
        shiftService.StartShift(agent);
    }
}

// Background task for processing queue
var queueProcessingTask = Task.Run(async () =>
{
    while (true)
    {
        chatQueueService.ProcessQueue(agentService);
        await Task.Delay(1000);
    }
});

// Background task for checking inactive sessions
var sessionMonitoringTask = Task.Run(async () =>
{
    while (true)
    {
        chatQueueService.CheckInactiveSessions();
        await Task.Delay(1000);
    }
});

// Background task for shift management
var shiftManagementTask = Task.Run(async () =>
{
    while (true)
    {
        shiftService.ProcessShiftChanges();
        await Task.Delay(60000); // Check every minute
    }
});

app.UseCors("AllowWebApp");

app.Run();
