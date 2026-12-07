using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Domain.Entities;

public class SessionMember
{
    public Guid Id { get; private set; }

    public Guid SessionId { get; private set; }

    public string DisplayName { get; private set; }

    public string TokenHash { get; private set; }

    public SessionMemberRole Role { get; private set; }

    public DateTime JoinedAtUtc { get; private set; }

    public DateTime LastSeenAtUtc { get; private set; }

    private SessionMember()
    {
        DisplayName = string.Empty;
        TokenHash = string.Empty;
    }

    internal SessionMember(
        Guid sessionId,
        string displayName,
        string tokenHash,
        SessionMemberRole role,
        DateTime joinedAtUtc)
    {
        if (sessionId == Guid.Empty)
        {
            throw new ArgumentException("Session ID cannot be empty.", nameof(sessionId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        EnsureUtc(joinedAtUtc, nameof(joinedAtUtc));

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role));
        }

        Id = Guid.NewGuid();
        SessionId = sessionId;
        DisplayName = displayName;
        TokenHash = tokenHash;
        Role = role;
        JoinedAtUtc = joinedAtUtc;
        LastSeenAtUtc = joinedAtUtc;
        ConnectionStatus = ConnectionStatus.Connected;
    }

    public ConnectionStatus ConnectionStatus { get; private set; }

    internal void UpdateConnectionStatus(ConnectionStatus status, DateTime lastSeenAtUtc)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ArgumentOutOfRangeException(nameof(status));
        }

        EnsureUtc(lastSeenAtUtc, nameof(lastSeenAtUtc));

        if (lastSeenAtUtc < LastSeenAtUtc)
        {
            throw new ArgumentException("Last seen time cannot move backwards.", nameof(lastSeenAtUtc));
        }

        ConnectionStatus = status;
        LastSeenAtUtc = lastSeenAtUtc;
    }

    private static void EnsureUtc(DateTime value, string parameterName)
    {
        if (value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("Timestamp must be UTC.", parameterName);
        }
    }
}
