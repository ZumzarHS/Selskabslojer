using Microsoft.AspNetCore.SignalR;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;

namespace Selskabslojer.Api.Hubs;

public class GameHub(
    IGameSessionRepository sessionRepository, 
    ISessionAccessTokenService accessTokenService) : Hub
{
    public async Task JoinSession(
        string sessionCode,
        string accessToken,
        CancellationToken cancellationToken)
    {
        var sessionCodeTrimmed = sessionCode.Trim().ToUpperInvariant();

        var session = await sessionRepository.GetBySessionCodeAsync(
            sessionCodeTrimmed,
            cancellationToken);

        if (session is null)
            throw new HubException("Session not found.");

        var accessTokenHash = accessTokenService.Hash(accessToken);

        var member = session.Members.FirstOrDefault(
            m => m.TokenHash == accessTokenHash);

        if (member is null)
            throw new HubException("Member not found.");

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            sessionCodeTrimmed,
            cancellationToken);
    }

    public async Task LeaveSession(
        string sessionCode,
        CancellationToken cancellationToken)
    {
        var sessionCodeTrimmed = sessionCode.Trim().ToUpperInvariant();

        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            sessionCodeTrimmed,
            cancellationToken);
    }
}