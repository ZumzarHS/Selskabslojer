using Selskabslojer.Api.Endpoints.Games.GetGames;
using Selskabslojer.Api.Endpoints.Sessions.CreateSession;
using Selskabslojer.Api.Endpoints.Sessions.ExecuteGameAction;
using Selskabslojer.Api.Endpoints.Sessions.GetGameState;
using Selskabslojer.Api.Endpoints.Sessions.GetSession;
using Selskabslojer.Api.Endpoints.Sessions.JoinSession;
using Selskabslojer.Api.Endpoints.Sessions.StartSession;
using Selskabslojer.Api.Games;
using Selskabslojer.Api.Hubs;
using Selskabslojer.Games.XorY;
using Selskabslojer.Games.XorY.SeedData;
using Selskabslojer.Platform.Application;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Infrastructure;
using Selskabslojer.Platform.Infrastructure.Persistence.Seed;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

builder.Services.AddPlatformApplication();
builder.Services.AddPlatformInfrastructure(
    builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.AddSingleton<IGameTemplateRegistry, GameTemplateRegistry>();
builder.Services.AddScoped<IGameModule, XorYGameModule>();

var app = builder.Build();

await app.Services.SeedPlatformDataAsync([XorYGameSeed.Create()]);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");
app.MapHub<GameHub>("/hubs/games");

app.MapCreateSessionEndpoint();
app.MapJoinSessionEndpoint();
app.MapGetSessionEndpoint();
app.MapStartSessionEndpoint();
app.MapGetGameStateEndpoint();
app.MapExecuteGameActionEndpoint();
app.MapGetGamesEndpoint();

app.Run();