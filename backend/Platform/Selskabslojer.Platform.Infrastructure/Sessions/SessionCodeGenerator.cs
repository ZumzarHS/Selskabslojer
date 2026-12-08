using System.Security.Cryptography;
using Selskabslojer.Platform.Application.Abstractions.Sessions;

namespace Selskabslojer.Platform.Infrastructure.Sessions;

public sealed class SessionCodeGenerator : ISessionCodeGenerator
{
    private const string Characters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int CodeLength = 6;

    public string Generate()
    {
        return new string(
            Enumerable.Range(0, CodeLength)
                .Select(_ => Characters[RandomNumberGenerator.GetInt32(Characters.Length)])
                .ToArray());
    }
}