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

        return new SessionAccessToken(token, Hash(token));
    }
    public string Hash(string token)
    {
        var hashBytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hashBytes);
    }
}