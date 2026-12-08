namespace Selskabslojer.Platform.Application.Common.Security;
public sealed record SessionAccessToken(
    string Token,
    string TokenHash);
