using Selskabslojer.Api.Common;
using Selskabslojer.Platform.Application.Features.Sessions.GetSession;

namespace Selskabslojer.Api.Endpoints.Sessions.GetSession;

public static class GetSessionEndpoint
{
    public static void MapGetSessionEndpoint(this WebApplication app)
    {
        app.MapGet("/api/sessions/{sessionCode}", GetSession)
            .WithTags("Sessions")
            .WithName("GetSession");
    }

    private static async Task<IResult> GetSession(
        string sessionCode,
        GetSessionQueryHandler handler,
        CancellationToken ct)
    {
        var query = new GetSessionQuery(sessionCode);

        var result = await handler.Handle(query, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        return Results.Ok(result.Value);
    }
}