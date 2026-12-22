namespace Selskabslojer.Api.Endpoints.Sessions.CreateSession;

public sealed record CreateSessionRequest(
    Guid GameId,
    string HostDisplayName,
    bool HostParticipates = false);
