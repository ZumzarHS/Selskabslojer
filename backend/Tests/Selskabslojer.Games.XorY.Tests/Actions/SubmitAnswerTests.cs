
using System.Text.Json;
using Selskabslojer.Games.XorY.Actions;
using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Domain.Enums;
using Xunit;

namespace Selskabslojer.Games.XorY.Tests.Actions;

public sealed class SubmitAnswerTests
{
    private static readonly Guid PlayerId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static readonly Guid HostId =
        Guid.Parse("22222222-2222-2222-2222-222222222222");

    private static readonly GamePlayer Player =
        new(PlayerId, "Player", SessionMemberRole.Player);

    private static readonly GamePlayer Host =
        new(HostId, "Host", SessionMemberRole.Host);

    [Fact]
    public void Execute_ValidAnswer_ReturnsUpdatedState()
    {
        // Arrange
        var players = new[] { Player, Host };

        // Act
        var result = Execute(
            player: Player,
            players: players,
            payload: """{"answer":"X"}""");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Value.IsCompleted);

        var answers = result.Value.State.GetProperty("answers");

        Assert.Equal(1, answers.GetArrayLength());
        Assert.Equal(PlayerId, answers[0].GetProperty("memberId").GetGuid());
        Assert.Equal("X", answers[0].GetProperty("answer").GetString());
    }

    [Fact]
    public void Execute_HostAttemptsToAnswer_ReturnsAnswerNotAllowed()
    {
        // Arrange
        var players = new[] { Player, Host };

        // Act
        var result = Execute(
            player: Host,
            players: players,
            payload: """{"answer":"X"}""");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.AnswerNotAllowed, result.Error);
    }

    [Fact]
    public void Execute_HostParticipates_HostCanSubmitAnswer()
    {
        // Act
        var result = Execute(
            player: Host,
            players: [Player, Host],
            payload: """{"answer":"Y"}""",
            hostParticipates: true);

        // Assert
        Assert.True(result.IsSuccess);
        var answer = Assert.Single(result.Value.State.GetProperty("answers").EnumerateArray());
        Assert.Equal(HostId, answer.GetProperty("memberId").GetGuid());
        Assert.Equal("Y", answer.GetProperty("answer").GetString());
    }

    [Fact]
    public void Execute_PlayerNotInSession_ReturnsPlayerNotFound()
    {
        // Arrange
        var players = new[] { Host };

        // Act
        var result = Execute(
            player: Player,
            players: players,
            payload: """{"answer":"X"}""");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.PlayerNotFound, result.Error);
    }

    [Fact]
    public void Execute_QuestionAlreadyRevealed_ReturnsAnswerNotAllowed()
    {
        // Act
        var result = Execute(
            player: Player,
            players: [Player, Host],
            isRevealed: true,
            payload: """{"answer":"X"}""");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.AnswerNotAllowed, result.Error);
    }

    [Fact]
    public void Execute_InvalidAnswer_ReturnsInvalidAnswer()
    {
        // Act
        var result = Execute(
            player: Player,
            players: [Player, Host],
            payload: """{"answer":"Z"}""");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.InvalidAnswer, result.Error);
    }

    [Fact]
    public void Execute_PlayerAlreadyAnswered_ReturnsAnswerAlreadySubmitted()
    {
        // Arrange
        var state = CreateState(
            answers: $$"""[{"memberId":"{{PlayerId}}","answer":"X"}]""");

        // Act
        var result = Execute(
            player: Player,
            players: [Player, Host],
            state: state,
            payload: """{"answer":"Y"}""");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.AnswerAlreadySubmitted, result.Error);
    }

    [Fact]
    public void Execute_InvalidPayload_ReturnsInvalidAction()
    {
        // Act
        var result = Execute(
            player: Player,
            players: [Player, Host],
            payload: "null");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.InvalidAction, result.Error);
    }

    private static JsonElement CreateConfiguration(bool hostParticipates = false)
    {
        return JsonElement.Parse(
            $$"""
            {
                "optionX": "Laks",
                "optionY": "Hval",
                "hostParticipates": {{hostParticipates.ToString().ToLowerInvariant()}},
                "questions": [
                    {
                        "text": "Hvilket dyr er et pattedyr?",
                        "correctAnswer": "Y"
                    }
                ]
            }
            """);
    }

    private static JsonElement CreateState(
        bool isRevealed = false,
        string answers = "[]")
    {
        return JsonElement.Parse(
            $$"""
            {
                "currentQuestionIndex": 0,
                "isRevealed": {{isRevealed.ToString().ToLowerInvariant()}},
                "answers": {{answers}}
            }
            """);
    }

    private static JsonElement CreatePayload(string payload)
    {
        return JsonElement.Parse(payload);
    }

    private static Selskabslojer.Platform.Application.Common.Results.Result<GameActionResult>
        Execute(
            GamePlayer player,
            IReadOnlyCollection<GamePlayer> players,
            string payload,
            bool isRevealed = false,
            JsonElement? state = null,
            bool hostParticipates = false)
    {
        return SubmitAnswer.Execute(
            configuration: CreateConfiguration(hostParticipates),
            state: state ?? CreateState(isRevealed),
            player: player,
            players: players,
            payload: CreatePayload(payload));
    }
}
