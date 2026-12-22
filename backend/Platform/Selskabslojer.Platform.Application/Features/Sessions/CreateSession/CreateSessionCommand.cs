namespace Selskabslojer.Platform.Application.Features.Sessions.CreateSession
{
    public sealed record CreateSessionCommand(
        Guid GameId,
        string HostDisplayName,
        bool HostParticipates = false);
}
