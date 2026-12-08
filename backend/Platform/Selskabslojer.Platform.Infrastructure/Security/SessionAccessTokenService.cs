using System.Security.Cryptography;
using System.Text;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Common.Security;

namespace Selskabslojer.Platform.Infrastructure.Security;

public sealed class SessionAccessTokenService : ISessionAccessTokenService
{
    public SessionAccessToken Generate()
    {
        var tokenBytes = RandomNumberGenerator.GetBytes(32);

        var token = Convert.ToBase64String(tokenBytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        var hashBytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        var tokenHash = Convert.ToHexString(hashBytes);

        return new SessionAccessToken(token, tokenHash);
    }
}