using Microsoft.AspNetCore.SignalR;
using Selskabslojer.Api.Common;
using Selskabslojer.Api.Hubs;
using Selskabslojer.Platform.Application.Features.Sessions.ExecuteGameAction;
using System.Text.Json;

namespace Selskabslojer.Api.Endpoints.Sessions.ExecuteGameAction;

public static class ExecuteGameActionEndpoint
{
    public static void MapExecuteGameActionEndpoint(this WebApplication app)
    {
        app.MapPost("/api/sessions/{sessionCode}/game-actions", ExecuteGameAction)
            .WithTags("Sessions")
            .WithName("ExecuteGameAction");
    }

    private static async Task<IResult> ExecuteGameAction(
        string sessionCode,
        HttpContext httpContext,
        ExecuteGameActionCommandHandler handler,
        ExecuteGameActionRequest request,
        IHubContext<GameHub> hubContext,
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

        if (string.IsNullOrWhiteSpace(request.Action))
            return Results.BadRequest("Action is required.");

        var command = new ExecuteGameActionCommand(
            sessionCode,
            accessToken,
            request.Action,
            request.Payload);

        var result = await handler.Handle(command, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        await hubContext.Clients
            .Group(sessionCode.Trim().ToUpperInvariant())
            .SendAsync("GameUpdated", cancellationToken: ct);

        return Results.Ok(result.Value);
    }
}
