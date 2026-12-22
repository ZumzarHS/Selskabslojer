using System.Text.Json;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Domain.Entities;

public class GameSession
{
    private readonly List<SessionMember> _members = [];

    public Guid Id { get; private set; }

    public Guid GameId { get; private set; }

    public string SessionCode { get; private set; }

    public GameSessionStatus Status { get; private set; }

    public string TemplateKey { get; private set; }

    public int TemplateVersion { get; private set; }

    public JsonElement ConfigurationSnapshot { get; private set; }

    public JsonElement State { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? StartedAtUtc { get; private set; }

    public DateTime? EndedAtUtc { get; private set; }
    private GameSession()
    {
        SessionCode = string.Empty;
        TemplateKey = string.Empty;
    }

    public GameSession(
        Game game,
        string sessionCode,
        int templateVersion,
        DateTime createdAtUtc,
        string hostDisplayName,
        string hostTokenHash,
        JsonElement? configurationSnapshot = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionCode);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(templateVersion);

        EnsureUtc(createdAtUtc, nameof(createdAtUtc));

        Id = Guid.NewGuid();
        GameId = game.Id;
        SessionCode = sessionCode.Trim().ToUpperInvariant();
        Status = GameSessionStatus.Lobby;
        TemplateKey = game.TemplateKey;
        TemplateVersion = templateVersion;
        ConfigurationSnapshot = CloneObject(
            configurationSnapshot ?? game.Configuration,
            nameof(configurationSnapshot));
        State = JsonSerializer.SerializeToElement(new { });
        CreatedAtUtc = createdAtUtc;
        _members.Add(new SessionMember(
            Id,
            hostDisplayName,
            hostTokenHash,
            SessionMemberRole.Host,
            createdAtUtc));
    }

    public IReadOnlyCollection<SessionMember> Members => _members.AsReadOnly();

    public SessionMember AddPlayer(string displayName, string tokenHash, DateTime joinedAtUtc)
    {
        if (Status != GameSessionStatus.Lobby)
        {
            throw new InvalidOperationException("Players can only join a session in the lobby.");
        }

        EnsureUtc(joinedAtUtc, nameof(joinedAtUtc));

        if (joinedAtUtc < CreatedAtUtc)
        {
            throw new ArgumentException("Join time cannot be before session creation.", nameof(joinedAtUtc));
        }

        var member = new SessionMember(
            Id,
            displayName,
            tokenHash,
            SessionMemberRole.Player,
            joinedAtUtc);
        _members.Add(member);
        return member;
    }

    public void Start(DateTime startedAtUtc)
    {
        EnsureUtc(startedAtUtc, nameof(startedAtUtc));

        if (Status != GameSessionStatus.Lobby)
        {
            throw new InvalidOperationException("Only a session in the lobby can be started.");
        }

        if (startedAtUtc < CreatedAtUtc)
        {
            throw new ArgumentException("Start time cannot be before session creation.", nameof(startedAtUtc));
        }

        Status = GameSessionStatus.InProgress;
        StartedAtUtc = startedAtUtc;
    }

    public void UpdateState(JsonElement state)
    {
        if (Status != GameSessionStatus.InProgress)
        {
            throw new InvalidOperationException("State can only be updated while the session is in progress.");
        }

        State = CloneObject(state, nameof(state));
    }

    public void Complete(DateTime endedAtUtc)
    {
        EnsureUtc(endedAtUtc, nameof(endedAtUtc));

        if (Status != GameSessionStatus.InProgress)
        {
            throw new InvalidOperationException("Only a session in progress can be completed.");
        }

        if (endedAtUtc < StartedAtUtc)
        {
            throw new ArgumentException("End time cannot be before the session start.", nameof(endedAtUtc));
        }

        Status = GameSessionStatus.Completed;
        EndedAtUtc = endedAtUtc;
    }

    public void DisconnectMember(Guid memberId, DateTime lastSeenAtUtc)
    {
        FindMember(memberId).UpdateConnectionStatus(ConnectionStatus.Disconnected, lastSeenAtUtc);
    }

    public void ReconnectMember(Guid memberId, DateTime lastSeenAtUtc)
    {
        FindMember(memberId).UpdateConnectionStatus(ConnectionStatus.Connected, lastSeenAtUtc);
    }

    private SessionMember FindMember(Guid memberId)
    {
        return _members.SingleOrDefault(member => member.Id == memberId)
            ?? throw new ArgumentException("Member does not belong to this session.", nameof(memberId));
    }

    private static JsonElement CloneObject(JsonElement value, string parameterName)
    {
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("State must be a JSON object.", parameterName);
        }

        return value.Clone();
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }
    }
}
