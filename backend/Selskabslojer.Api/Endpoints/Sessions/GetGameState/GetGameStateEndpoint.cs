using Selskabslojer.Api.Common;
using Selskabslojer.Platform.Application.Features.Sessions.GetGameState;

namespace Selskabslojer.Api.Endpoints.Sessions.GetGameState;

public static class GetGameStateEndpoint
{
    public static void MapGetGameStateEndpoint(this WebApplication app)
    {
        app.MapGet("/api/sessions/{sessionCode}/game-state", GetGameState)
            .WithTags("Sessions")
            .WithName("GetGameState");
    }
    private static async Task<IResult> GetGameState(
        string sessionCode,
        HttpContext httpContext,
        GetGameStateQueryHandler handler,
        CancellationToken ct)
    {
        var authorizationHeader =
            httpContext.Request.Headers.Authorization.ToString();

        if (!authorizationHeader.StartsWith(
                "Bearer ",
                StringComparison.OrdinalIgnoreCase))
        {
            return Results.Unauthorized();
        }

        var accessToken = authorizationHeader["Bearer ".Length..].Trim();

        if (string.IsNullOrWhiteSpace(accessToken))
            return Results.Unauthorized();

        var query = new GetGameStateQuery(
            sessionCode,
            accessToken);

        var result = await handler.Handle(query, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        return Results.Ok(result.Value);
    }
}
