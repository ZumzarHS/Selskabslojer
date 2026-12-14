using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Abstractions.Games;

public sealed record GamePlayer(
    Guid MemberId,
    string DisplayName,
    SessionMemberRole Role);
