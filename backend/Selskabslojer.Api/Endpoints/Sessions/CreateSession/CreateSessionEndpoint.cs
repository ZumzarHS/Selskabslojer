using Selskabslojer.Api.Common;
using Selskabslojer.Platform.Application.Features.Sessions.CreateSession;

namespace Selskabslojer.Api.Endpoints.Sessions.CreateSession;

public static class CreateSessionEndpoint
{
    public static void MapCreateSessionEndpoint(this WebApplication app)
    {
        app.MapPost("/api/sessions", CreateSession)
            .WithTags("Sessions")
            .WithName("CreateSession");
    }

    private static async Task<IResult> CreateSession(
        CreateSessionRequest request,
        CreateSessionCommandHandler handler,
        CancellationToken ct)
    {
        var command = new CreateSessionCommand(
            request.GameId,
            request.HostDisplayName,
            request.HostParticipates);

        var result = await handler.Handle(command, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        return Results.Created(
            $"/api/sessions/{result.Value.SessionId}",
            result.Value);
    }
}