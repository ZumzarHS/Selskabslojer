using Selskabslojer.Api.Common;
using Selskabslojer.Api.Endpoints.Sessions.JoinSession;
using Selskabslojer.Platform.Application.Features.Sessions.JoinSession;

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
        CancellationToken ct)
    {
        var command = new JoinSessionCommand(
            sessionCode,
            request.DisplayName);

        var result = await handler.Handle(command, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        return Results.Ok(result.Value);
    }
}