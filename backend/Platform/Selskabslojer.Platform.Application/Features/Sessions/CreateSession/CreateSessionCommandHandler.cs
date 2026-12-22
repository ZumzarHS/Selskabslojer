using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Application.Abstractions.Persistence;
using Selskabslojer.Platform.Application.Abstractions.Security;
using Selskabslojer.Platform.Application.Abstractions.Sessions;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Platform.Application.Features.Sessions.CreateSession;

public sealed class CreateSessionCommandHandler(
    IGameRepository gameRepository,
    IGameSessionRepository sessionRepository,
    IGameTemplateRegistry templateRegistry,
    IEnumerable<IGameModule> gameModules,
    ISessionCodeGenerator sessionCodeGenerator,
    ISessionAccessTokenService accessTokenService)
{
    public async Task<Result<CreateSessionResult>> Handle(
        CreateSessionCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Find game
        var game = await gameRepository.GetByIdAsync(
            command.GameId,
            cancellationToken);

        if (game is null)
            return Result<CreateSessionResult>.Failure(
                CreateSessionErrors.GameNotFound);

        // 2. Check visibility
        if (game.Visibility != GameVisibility.Public)
            return Result<CreateSessionResult>.Failure(
                CreateSessionErrors.GameNotPublic);

        // 3. Find template
        var template = templateRegistry.GetByKey(game.TemplateKey);

        if (template is null)
            return Result<CreateSessionResult>.Failure(
                CreateSessionErrors.TemplateNotFound);

        var gameModule = gameModules.FirstOrDefault(
            module => module.TemplateKey == game.TemplateKey);

        if (gameModule is null)
            return Result<CreateSessionResult>.Failure(
                CreateSessionErrors.TemplateNotFound);

        if (command.HostParticipates && !gameModule.SupportsHostParticipation)
            return Result<CreateSessionResult>.Failure(
                CreateSessionErrors.HostParticipationNotSupported);

        var sessionConfigurationResult = gameModule.CreateSessionConfiguration(
            game.Configuration,
            command.HostParticipates);

        if (sessionConfigurationResult.IsFailure)
            return Result<CreateSessionResult>.Failure(sessionConfigurationResult.Error);

        var sessionConfiguration = sessionConfigurationResult.Value;

        // 4. Generate unique session code
        const int maxAttempts = 5;
        string? sessionCode = null;

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var candidate = sessionCodeGenerator.Generate();

            if (!await sessionRepository.SessionCodeExistsAsync(
                    candidate,
                    cancellationToken))
            {
                sessionCode = candidate;
                break;
            }
        }

        if (sessionCode is null)
            return Result<CreateSessionResult>.Failure(
                CreateSessionErrors.SessionCodeGenerationFailed);

        // 5. Generate host access token
        var accessToken = accessTokenService.Generate();

        // 6. Create session
        var session = new GameSession(
            game,
            sessionCode,
            template.Version,
            DateTime.UtcNow,
            command.HostDisplayName,
            accessToken.TokenHash,
            sessionConfiguration);

        // 7. Save session
        await sessionRepository.AddAsync(session, cancellationToken);

        // 8. Return result
        var result = new CreateSessionResult(
            session.Id,
            session.SessionCode,
            session.Members.Single(member => member.Role == SessionMemberRole.Host).Id,
            accessToken.Token);

        return Result<CreateSessionResult>.Success(result);
    }
}