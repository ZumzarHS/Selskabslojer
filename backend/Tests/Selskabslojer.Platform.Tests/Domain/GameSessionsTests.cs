using System.Text.Json;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Tests.Domain;

public class GameSessionTests
{
    [Fact]
    public void NewSessionHasOneHostAndStartsInLobby()
    {
        var session = GameTests.CreateSession();

        Assert.Equal(GameSessionStatus.Lobby, session.Status);
        Assert.Equal("AB12CD", session.SessionCode);
        Assert.Single(session.Members);
        Assert.Equal(SessionMemberRole.Host, session.Members.Single().Role);
        Assert.Equal(ConnectionStatus.Connected, session.Members.Single().ConnectionStatus);
        Assert.Equal("xor-y", session.TemplateKey);
        Assert.Equal(1, session.TemplateVersion);
    }

    [Fact]
    public void SessionCanStartUpdateStateAndCompleteOnlyOnce()
    {
        using var state = JsonDocument.Parse("""{"round":2}""");
        var session = GameTests.CreateSession();

        session.Start(GameTests.Utc(3));
        session.UpdateState(state.RootElement);
        session.Complete(GameTests.Utc(4));

        Assert.Equal(GameSessionStatus.Completed, session.Status);
        Assert.Equal(GameTests.Utc(3), session.StartedAtUtc);
        Assert.Equal(GameTests.Utc(4), session.EndedAtUtc);
        Assert.Equal("{\"round\":2}", session.State.GetRawText());
        Assert.Throws<InvalidOperationException>(() => session.Start(GameTests.Utc(5)));
        Assert.Throws<InvalidOperationException>(() => session.UpdateState(state.RootElement));
        Assert.Throws<InvalidOperationException>(() => session.Complete(GameTests.Utc(5)));
    }

    [Fact]
    public void SessionCannotCompleteBeforeStartingOrStartBeforeCreation()
    {
        var session = GameTests.CreateSession();

        Assert.Throws<InvalidOperationException>(() => session.Complete(GameTests.Utc(3)));
        Assert.Throws<ArgumentException>(() => session.Start(GameTests.Utc(1)));
        Assert.Equal(GameSessionStatus.Lobby, session.Status);
        Assert.Null(session.StartedAtUtc);
        Assert.Null(session.EndedAtUtc);
    }

    [Fact]
    public void PlayersCanJoinOnlyBeforeTheSessionStarts()
    {
        var session = GameTests.CreateSession();
        var player = session.AddPlayer("Player", "player-token-hash", GameTests.Utc(3));

        Assert.Equal(session.Id, player.SessionId);
        Assert.Equal(SessionMemberRole.Player, player.Role);
        Assert.Equal(GameTests.Utc(3), player.JoinedAtUtc);

        session.Start(GameTests.Utc(4));

        Assert.Throws<InvalidOperationException>(() =>
            session.AddPlayer("Late player", "late-token-hash", GameTests.Utc(5)));
        Assert.Equal(2, session.Members.Count);
    }

    [Fact]
    public void DisconnectedMemberRemainsInSessionAndCanReconnect()
    {
        var session = GameTests.CreateSession();
        var player = session.AddPlayer("Player", "player-token-hash", GameTests.Utc(3));

        session.DisconnectMember(player.Id, GameTests.Utc(4));

        Assert.Contains(player, session.Members);
        Assert.Equal(ConnectionStatus.Disconnected, player.ConnectionStatus);
        Assert.Equal(GameTests.Utc(4), player.LastSeenAtUtc);

        session.ReconnectMember(player.Id, GameTests.Utc(5));

        Assert.Contains(player, session.Members);
        Assert.Equal(ConnectionStatus.Connected, player.ConnectionStatus);
        Assert.Equal(GameTests.Utc(5), player.LastSeenAtUtc);
        Assert.Equal("player-token-hash", player.TokenHash);
    }

    [Fact]
    public void MemberOperationsRejectMembersFromAnotherSession()
    {
        var session = GameTests.CreateSession();
        var otherSession = GameTests.CreateSession();
        var member = otherSession.Members.Single();

        Assert.Throws<ArgumentException>(() => session.DisconnectMember(member.Id, GameTests.Utc(3)));
        Assert.Equal(ConnectionStatus.Connected, member.ConnectionStatus);
    }
}
