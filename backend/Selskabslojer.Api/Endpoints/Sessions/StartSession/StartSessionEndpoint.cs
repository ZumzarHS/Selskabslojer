using Microsoft.AspNetCore.SignalR;
using Selskabslojer.Api.Common;
using Selskabslojer.Api.Hubs;
using Selskabslojer.Platform.Application.Features.Sessions.StartSession;

namespace Selskabslojer.Api.Endpoints.Sessions.StartSession;

public static class StartSessionEndpoint
{
    public static void MapStartSessionEndpoint(this WebApplication app)
    {
        app.MapPost("/api/sessions/{sessionCode}/start", StartSession)
            .WithTags("Sessions")
            .WithName("StartSession");
    }
    private static async Task<IResult> StartSession(
        string sessionCode,
        HttpContext httpContext,
        StartSessionCommandHandler handler,
        IHubContext<GameHub> hubContext,
        CancellationToken ct)
    {
        var authorizationHeader = httpContext.Request.Headers.Authorization.ToString();

        if (!authorizationHeader.StartsWith(
        "Bearer ",
        StringComparison.OrdinalIgnoreCase))
        {
            return Results.Unauthorized();
        }

        var accessToken = authorizationHeader["Bearer ".Length..].Trim();

        if (string.IsNullOrWhiteSpace(accessToken))
            return Results.Unauthorized();

        var command = new StartSessionCommand(
            sessionCode, accessToken);

        var result = await handler.Handle(command, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        await hubContext.Clients
            .Group(sessionCode.Trim().ToUpperInvariant())
            .SendAsync("SessionUpdated", cancellationToken: ct);

        return Results.Ok();
    }
}
