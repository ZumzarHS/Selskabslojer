using Selskabslojer.Platform.Application.Common.Security;

namespace Selskabslojer.Platform.Application.Abstractions.Security;

public interface ISessionAccessTokenService
{
    SessionAccessToken Generate();
    string Hash(string token);
}
