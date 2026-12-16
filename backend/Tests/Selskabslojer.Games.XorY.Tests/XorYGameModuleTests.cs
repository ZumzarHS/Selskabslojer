using Selskabslojer.Games.XorY.Common;
using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Games.XorY.Views;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Domain.Enums;
using System.Text.Json;

namespace Selskabslojer.Games.XorY.Tests;

public class XorYGameModuleTests
{
    private static readonly JsonSerializerOptions SerializerOptions =
        new(JsonSerializerDefaults.Web);

    private readonly XorYGameModule _module = new();

    [Fact]
    public void GetGameView_WhenHostRequestsView_ReturnsAggregatedAnswers()
    {
        // Arrange
        var hostId = Guid.NewGuid();
        var player1Id = Guid.NewGuid();
        var player2Id = Guid.NewGuid();

        var players = new[]
        {
            new GamePlayer(hostId, "Host", SessionMemberRole.Host),
            new GamePlayer(player1Id, "Player 1", SessionMemberRole.Player),
            new GamePlayer(player2Id, "Player 2", SessionMemberRole.Player)
        };

        var configuration = new XorYConfiguration(
            "Laks",
            "Hval",
            [
                new XorYQuestion(
                    "Hvilket dyr er et pattedyr?",
                    "Y",
                    "Hvaler er pattedyr.")
            ]);

        var state = new GameState(
            CurrentQuestionIndex: 0,
            IsRevealed: true,
            Answers:
            [
                new PlayerAnswer(player1Id, "X"),
                new PlayerAnswer(player2Id, "Y")
            ]);

        // Act
        var result = _module.GetGameView(
            JsonSerializer.SerializeToElement(configuration, SerializerOptions),
            JsonSerializer.SerializeToElement(state, SerializerOptions),
            players[0],
            players);

        // Assert
        Assert.True(result.IsSuccess);

        var view = result.Value.Deserialize<HostGameView>(SerializerOptions);

        Assert.NotNull(view);
        Assert.Equal("Hvilket dyr er et pattedyr?", view.Question);
        Assert.Equal(2, view.AnsweredCount);
        Assert.Equal(3, view.TotalPlayers);
        Assert.Equal("Y", view.CorrectAnswer);
        Assert.Equal(1, view.AnswerCountX);
        Assert.Equal(1, view.AnswerCountY);
    }

    [Fact]
    public void GetGameView_WhenPlayerRequestsView_ReturnsOnlyOwnAnswer()
    {
        // Arrange
        var hostId = Guid.NewGuid();
        var player1Id = Guid.NewGuid();
        var player2Id = Guid.NewGuid();

        var players = new[]
        {
            new GamePlayer(hostId, "Host", SessionMemberRole.Host),
            new GamePlayer(player1Id, "Player 1", SessionMemberRole.Player),
            new GamePlayer(player2Id, "Player 2", SessionMemberRole.Player)
        };

        var configuration = new XorYConfiguration(
            "Laks",
            "Hval",
            [
                new XorYQuestion(
                    "Hvilket dyr er et pattedyr?",
                    "Y")
            ]);

        var state = new GameState(
            CurrentQuestionIndex: 0,
            IsRevealed: true,
            Answers:
            [
                new PlayerAnswer(player1Id, "X"),
                new PlayerAnswer(player2Id, "Y")
            ]);

        // Act
        var result = _module.GetGameView(
            JsonSerializer.SerializeToElement(configuration, SerializerOptions),
            JsonSerializer.SerializeToElement(state, SerializerOptions),
            players[1],
            players);

        // Assert
        Assert.True(result.IsSuccess);

        var view = result.Value.Deserialize<PlayerGameView>(SerializerOptions);

        Assert.NotNull(view);
        Assert.Equal("Laks", view.OptionX);
        Assert.Equal("Hval", view.OptionY);
        Assert.Equal("X", view.MyAnswer);
        Assert.Equal("Y", view.CorrectAnswer);
    }

    [Fact]
    public void ExecuteGameAction_SubmitAnswer_ExecutesAction()
    {
        // Arrange
        var playerId = Guid.NewGuid();

        var player = new GamePlayer(
            playerId,
            "Player",
            SessionMemberRole.Player);

        IReadOnlyCollection<GamePlayer> players = [player];

        var configuration = new XorYConfiguration(
            "Laks",
            "Hval",
            [
                new XorYQuestion(
                "Hvilket dyr er et pattedyr?",
                "Y")
            ]);

        var state = new GameState(
            CurrentQuestionIndex: 0,
            IsRevealed: false,
            Answers: []);

        var payload = JsonSerializer.SerializeToElement(
            new { Answer = "X" },
            SerializerOptions);

        // Act
        var result = _module.ExecuteGameAction(
            JsonSerializer.SerializeToElement(configuration, SerializerOptions),
            JsonSerializer.SerializeToElement(state, SerializerOptions),
            player,
            players,
            "SubmitAnswer",
            payload);

        // Assert
        Assert.True(result.IsSuccess);

        var updatedState = result.Value.State.Deserialize<GameState>(SerializerOptions);

        Assert.NotNull(updatedState);
        Assert.Single(updatedState.Answers);
        Assert.Equal(playerId, updatedState.Answers[0].MemberId);
        Assert.Equal("X", updatedState.Answers[0].Answer);
        Assert.False(result.Value.IsCompleted);
    }

    [Fact]
    public void ExecuteGameAction_RevealAnswer_ExecutesAction()
    {
        // Arrange
        var host = new GamePlayer(
            Guid.NewGuid(),
            "Host",
            SessionMemberRole.Host);
        var configuration = new XorYConfiguration(
            "Laks",
            "Hval",
            [new XorYQuestion("Hvilket dyr er et pattedyr?", "Y")]);
        var state = new GameState(0, false, []);

        // Act
        var result = _module.ExecuteGameAction(
            JsonSerializer.SerializeToElement(configuration, SerializerOptions),
            JsonSerializer.SerializeToElement(state, SerializerOptions),
            host,
            [host],
            "RevealAnswer",
            JsonSerializer.SerializeToElement(new { }, SerializerOptions));

        // Assert
        Assert.True(result.IsSuccess);
        var updatedState = result.Value.State.Deserialize<GameState>(SerializerOptions);

        Assert.NotNull(updatedState);
        Assert.True(updatedState.IsRevealed);
        Assert.False(result.Value.IsCompleted);
    }

    [Fact]
    public void ExecuteGameAction_UnknownAction_ReturnsInvalidAction()
    {
        // Arrange
        var player = new GamePlayer(
            Guid.NewGuid(),
            "Player",
            SessionMemberRole.Player);

        // Act
        var result = _module.ExecuteGameAction(
            JsonSerializer.SerializeToElement(new { }, SerializerOptions),
            JsonSerializer.SerializeToElement(new { }, SerializerOptions),
            player,
            [player],
            "UnknownAction",
            JsonSerializer.SerializeToElement(new { }, SerializerOptions));

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(XorYGameErrors.InvalidAction, result.Error);
    }

}
