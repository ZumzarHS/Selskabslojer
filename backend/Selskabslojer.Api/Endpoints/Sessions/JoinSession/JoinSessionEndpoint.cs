using Microsoft.AspNetCore.SignalR;
using Selskabslojer.Api.Common;
using Selskabslojer.Api.Hubs;
using Selskabslojer.Platform.Application.Features.Sessions.JoinSession;

namespace Selskabslojer.Api.Endpoints.Sessions.JoinSession;

public static class JoinSessionEndpoint
{
    public static void MapJoinSessionEndpoint(this WebApplication app)
    {
        app.MapPost("/api/sessions/{sessionCode}/join", JoinSession)
            .WithTags("Sessions")
            .WithName("JoinSession");
    }

    private static async Task<IResult> JoinSession(
        string sessionCode,
        JoinSessionRequest request,
        JoinSessionCommandHandler handler,
        IHubContext<GameHub> hubContext,
        CancellationToken ct)
    {
        var command = new JoinSessionCommand(
            sessionCode,
            request.DisplayName);

        var result = await handler.Handle(command, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        await hubContext.Clients
            .Group(sessionCode.Trim().ToUpperInvariant())
            .SendAsync("SessionUpdated", cancellationToken: ct);

        return Results.Ok(result.Value);
    }
}