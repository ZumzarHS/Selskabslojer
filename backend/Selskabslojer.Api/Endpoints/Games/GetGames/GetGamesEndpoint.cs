using Selskabslojer.Api.Common;
using Selskabslojer.Platform.Application.Features.Games.GetGames;

namespace Selskabslojer.Api.Endpoints.Games.GetGames;

public static class GetGamesEndpoint
{
    public static void MapGetGamesEndpoint(this WebApplication app)
    {
        app.MapGet("/api/games", GetGames)
            .WithTags("Games")
            .WithName("GetGames");
    }

    private static async Task<IResult> GetGames(
        GetGamesQueryHandler handler,
        CancellationToken ct)
    {
        var query = new GetGamesQuery();

        var games = await handler.Handle(query, ct);

        return Results.Ok(games);
    }
}