using System.Text.Json;
using Selskabslojer.Games.XorY.Actions;
using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Platform.Application.Common.Results;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Domain.Enums;

namespace Selskabslojer.Games.XorY.Tests.Actions;

public sealed class NextQuestionTests
{
    private static readonly Guid PlayerId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid HostId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly GamePlayer Player =
        new(PlayerId, "Player", SessionMemberRole.Player);

    private static readonly GamePlayer Host =
        new(HostId, "Host", SessionMemberRole.Host);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Execute_HostAdvancesToNextQuestion_UpdatesStateAndResetsAnswers(
        bool hostParticipates)
    {
        // Arrange
        var answers = $$"""[{"memberId":"{{PlayerId}}","answer":"X"}]""";
        var state = CreateState(
            currentQuestionIndex: 0,
            isRevealed: true,
            answers: answers);

        // Act
        var result = Execute(
            Host,
            [Player, Host],
            state: state,
            hostParticipates: hostParticipates);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsCompleted);

        var updatedState = result.Value.State;

        Assert.Equal(1, updatedState.GetProperty("currentQuestionIndex").GetInt32());
        Assert.False(updatedState.GetProperty("isRevealed").GetBoolean());
        Assert.Empty(updatedState.GetProperty("answers").EnumerateArray());
    }

    [Fact]
    public void Execute_PlayerAttemptsToAdvance_ReturnsHostOnlyAction()
    {
        // Act
        var result = Execute(
            Player,
            [Player, Host],
            isRevealed: true,
            hostParticipates: true);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.HostOnlyAction, result.Error);
    }

    [Fact]
    public void Execute_PlayerNotInSession_ReturnsPlayerNotFound()
    {
        // Act
        var result = Execute(Host, [Player], isRevealed: true);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.PlayerNotFound, result.Error);
    }

    [Fact]
    public void Execute_AnswerNotRevealed_ReturnsAnswerNotRevealed()
    {
        // Act
        var result = Execute(Host, [Player, Host]);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.AnswerNotRevealed, result.Error);
    }

    [Fact]
    public void Execute_LastQuestion_CompletesGame()
    {
        // Arrange
        var state = CreateState(
            currentQuestionIndex: 1,
            isRevealed: true);

        // Act
        var result = Execute(Host, [Player, Host], state: state);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value.IsCompleted);
        Assert.Equal(1, result.Value.State.GetProperty("currentQuestionIndex").GetInt32());
        Assert.True(result.Value.State.GetProperty("isRevealed").GetBoolean());
    }

    [Fact]
    public void Execute_InvalidConfiguration_ReturnsInvalidConfiguration()
    {
        // Arrange
        var configuration = CreateConfiguration(optionX: "Same", optionY: "Same");

        // Act
        var result = Execute(
            Host,
            [Host],
            isRevealed: true,
            configuration: configuration);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.InvalidConfiguration, result.Error);
    }

    [Fact]
    public void Execute_InvalidState_ReturnsInvalidState()
    {
        // Arrange
        var state = CreateState(
            currentQuestionIndex: 2,
            isRevealed: true);

        // Act
        var result = Execute(Host, [Host], state: state);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.InvalidState, result.Error);
    }

    private static JsonElement CreateConfiguration(
        string optionX = "Laks",
        string optionY = "Hval",
        bool hostParticipates = false)
    {
        return JsonElement.Parse(
            $$"""
            {
                "optionX": "{{optionX}}",
                "optionY": "{{optionY}}",
                "hostParticipates": {{hostParticipates.ToString().ToLowerInvariant()}},
                "questions": [
                    {
                        "text": "Hvilket dyr er et pattedyr?",
                        "correctAnswer": "Y"
                    },
                    {
                        "text": "Hvilket dyr lever i vand?",
                        "correctAnswer": "X"
                    }
                ]
            }
            """);
    }

    private static JsonElement CreateState(
        int currentQuestionIndex = 0,
        bool isRevealed = false,
        string answers = "[]")
    {
        return JsonElement.Parse(
            $$"""
            {
                "currentQuestionIndex": {{currentQuestionIndex}},
                "isRevealed": {{isRevealed.ToString().ToLowerInvariant()}},
                "answers": {{answers}}
            }
            """);
    }

    private static Result<GameActionResult>
        Execute(
            GamePlayer player,
            IReadOnlyCollection<GamePlayer> players,
            bool isRevealed = false,
            JsonElement? configuration = null,
            JsonElement? state = null,
            bool hostParticipates = false)
    {
        return NextQuestion.Execute(
            configuration: configuration ?? CreateConfiguration(hostParticipates: hostParticipates),
            state: state ?? CreateState(isRevealed: isRevealed),
            player: player,
            players: players);
    }
}
