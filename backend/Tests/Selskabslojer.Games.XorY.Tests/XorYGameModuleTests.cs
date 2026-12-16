
using System.Text.Json;
using Selskabslojer.Games.XorY;
using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Games.XorY.State;
using Selskabslojer.Games.XorY.Views;
using Selskabslojer.Platform.Application.Abstractions.Games;
using Selskabslojer.Platform.Domain.Enums;
using Xunit;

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
}
