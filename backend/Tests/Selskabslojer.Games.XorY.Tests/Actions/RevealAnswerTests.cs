using System.Text.Json;
using Selskabslojer.Games.XorY.Actions;
using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Domain.Enums;
using Selskabslojer.Platform.Application.Common.Results;

namespace Selskabslojer.Games.XorY.Tests.Actions;

public sealed class RevealAnswerTests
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
    public void Execute_HostRevealsAnswer_PreservesQuestionAndAnswers(
        bool hostParticipates)
    {
        // Arrange
        var answers = $$"""[{"memberId":"{{PlayerId}}","answer":"X"},{"memberId":"33333333-3333-3333-3333-333333333333","answer":"Y"}]""";
        var state = CreateState(currentQuestionIndex: 1, answers: answers);

        // Act
        var result = Execute(
            Host,
            [Player, Host],
            state: state,
            hostParticipates: hostParticipates);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsCompleted);
        Assert.Equal(1, result.Value.State.GetProperty("currentQuestionIndex").GetInt32());
        Assert.True(result.Value.State.GetProperty("isRevealed").GetBoolean());

        var updatedAnswers = result.Value.State.GetProperty("answers");
        Assert.Equal(2, updatedAnswers.GetArrayLength());
        Assert.Equal(PlayerId, updatedAnswers[0].GetProperty("memberId").GetGuid());
        Assert.Equal("X", updatedAnswers[0].GetProperty("answer").GetString());
        Assert.Equal(Guid.Parse("33333333-3333-3333-3333-333333333333"), updatedAnswers[1].GetProperty("memberId").GetGuid());
        Assert.Equal("Y", updatedAnswers[1].GetProperty("answer").GetString());
    }

    [Fact]
    public void Execute_PlayerAttemptsToReveal_ReturnsHostOnlyAction()
    {
        // Act
        var result = Execute(
            Player,
            [Player, Host],
            hostParticipates: true);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.HostOnlyAction, result.Error);
    }

    [Fact]
    public void Execute_PlayerNotInSession_ReturnsPlayerNotFound()
    {
        // Act
        var result = Execute(Player, [Host]);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.PlayerNotFound, result.Error);
    }

    [Fact]
    public void Execute_QuestionAlreadyRevealed_ReturnsAnswerAlreadyRevealed()
    {
        // Act
        var result = Execute(Host, [Player, Host], isRevealed: true);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.AnswerAlreadyRevealed, result.Error);
    }

    [Fact]
    public void Execute_SomePlayersHaveNotAnswered_RevealsWithoutAddingAnswers()
    {
        // Arrange
        var players = new[]
        {
            Player,
            Host,
            new GamePlayer(Guid.NewGuid(), "Player 2", SessionMemberRole.Player)
        };
        var state = CreateState(
            answers: $$"""[{"memberId":"{{PlayerId}}","answer":"X"}]""");

        // Act
        var result = Execute(Host, players, state: state);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsCompleted);
        var updatedAnswers = result.Value.State.GetProperty("answers");
        Assert.Single(updatedAnswers.EnumerateArray());
        Assert.Equal(PlayerId, updatedAnswers[0].GetProperty("memberId").GetGuid());
        Assert.Equal("X", updatedAnswers[0].GetProperty("answer").GetString());
    }

    [Fact]
    public void Execute_InvalidConfiguration_ReturnsInvalidConfiguration()
    {
        // Arrange
        var configuration = CreateConfiguration(optionX: "Same", optionY: "Same");

        // Act
        var result = Execute(Host, [Host], configuration: configuration);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.InvalidConfiguration, result.Error);
    }

    [Fact]
    public void Execute_InvalidState_ReturnsInvalidState()
    {
        // Arrange
        var state = CreateState(currentQuestionIndex: 2);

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
        return RevealAnswer.Execute(
            configuration: configuration ?? CreateConfiguration(hostParticipates: hostParticipates),
            state: state ?? CreateState(isRevealed: isRevealed),
            player: player,
            players: players);
    }
}
