
using System.Text.Json;
using Selskabslojer.Games.XorY.SeedData;

namespace Selskabslojer.Games.XorY.Tests.SeedData;

public class XorYGameSeedTests
{
    [Fact]
    public void LaksVsHvalSerializesGameWideOptionsAndQuestionFieldsUsingCamelCase()
    {
        var definition = XorYGameSeed.Create()
            .Single(game => game.Title == "Laks eller Hval");

        var configuration = definition.Configuration;

        Assert.Equal("Laks", configuration.GetProperty("optionX").GetString());
        Assert.Equal("Hval", configuration.GetProperty("optionY").GetString());
        Assert.False(configuration.GetProperty("hostParticipates").GetBoolean());

        var questions = configuration.GetProperty("questions");
        Assert.True(questions.GetArrayLength() >= 2);

        var firstQuestion = questions[0];
        Assert.Equal("Hvilken af de to er et pattedyr?", firstQuestion.GetProperty("text").GetString());
        Assert.Equal("Y", firstQuestion.GetProperty("correctAnswer").GetString());
        Assert.Equal(
            "Hvaler er pattedyr og trækker vejret med lunger.",
            firstQuestion.GetProperty("explanation").GetString());
    }

    [Fact]
    public void TrumpVsMetteFSerializesCorrectOptionsAndQuestions()
    {
        var definition = XorYGameSeed.Create()
            .Single(game => game.Title == "Donald Trump vs Mette Frederiksen");

        var configuration = definition.Configuration;

        Assert.Equal("Donald Trump", configuration.GetProperty("optionX").GetString());
        Assert.Equal("Mette Frederiksen", configuration.GetProperty("optionY").GetString());
        Assert.False(configuration.GetProperty("hostParticipates").GetBoolean());

        var questions = configuration.GetProperty("questions");

        Assert.True(questions.GetArrayLength() >= 2);

        var firstQuestion = questions[0];

        Assert.Equal(
            "De har gjort mig mere hård. Ikke indeni. Men i debatterne.",
            firstQuestion.GetProperty("text").GetString());
        Assert.Equal("Y", firstQuestion.GetProperty("correctAnswer").GetString());
        Assert.Equal("Nytårstalen 2026", firstQuestion.GetProperty("explanation").GetString());
    }

    [Fact]
    public void EveryQuestionHasValidAnswerAndExplanationIsOptional()
    {
        var games = XorYGameSeed.Create();
        var hasQuestionWithoutExplanation = false;

        foreach (var game in games)
        {
            var questions = game.Configuration.GetProperty("questions");

            foreach (var question in questions.EnumerateArray())
            {
                Assert.False(string.IsNullOrWhiteSpace(question.GetProperty("text").GetString()));
                Assert.Contains(question.GetProperty("correctAnswer").GetString(), new[] { "X", "Y" });

                if (question.TryGetProperty("explanation", out var explanation))
                {
                    Assert.Equal(JsonValueKind.String, explanation.ValueKind);
                    Assert.False(string.IsNullOrWhiteSpace(explanation.GetString()));
                }
                else
                {
                    hasQuestionWithoutExplanation = true;
                }
            }
        }

        Assert.True(hasQuestionWithoutExplanation);
    }

    [Fact]
    public void CreateReturnsStableGameSeedIdentities()
    {
        var first = XorYGameSeed.Create();
        var second = XorYGameSeed.Create();

        Assert.Equal(first.Count, second.Count);

        foreach (var game in first)
        {
            var matchingGame = second.Single(x => x.Id == game.Id);

            Assert.NotEqual(Guid.Empty, game.Id);
            Assert.Equal(game.Title, matchingGame.Title);
            Assert.Equal(game.Description, matchingGame.Description);
            Assert.Equal(game.TemplateKey, matchingGame.TemplateKey);
        }

        Assert.Equal(2, first.Count);
        Assert.Equal(2, first.Select(x => x.Id).Distinct().Count());
    }
}
