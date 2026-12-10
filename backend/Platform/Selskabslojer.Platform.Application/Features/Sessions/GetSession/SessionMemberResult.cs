using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.GetSession;

public sealed record SessionMemberResult(
    Guid MemberId,
    string DisplayName,
    SessionMemberRole Role,
    ConnectionStatus ConnectionStatus);
