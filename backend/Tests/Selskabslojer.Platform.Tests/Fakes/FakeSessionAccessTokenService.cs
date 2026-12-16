using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Security;

namespace Selskabslojer.Platform.Tests.Fakes;

public sealed class FakeSessionAccessTokenService : ISessionAccessTokenService
{
    public SessionAccessToken Generate()
    {
        return new SessionAccessToken(
            "raw-access-token",
            "hashed-access-token");
    }

    public string Hash(string token)
    {
        return token == "raw-access-token"
            ? "hashed-access-token"
            : "unexpected-token-hash";
    }
}