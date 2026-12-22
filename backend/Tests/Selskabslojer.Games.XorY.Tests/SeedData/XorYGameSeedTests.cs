using System.Text.Json;
using Selskabslojer.Games.XorY.SeedData;

namespace Selskabslojer.Games.XorY.Tests.SeedData;

public class XorYGameSeedTests
{
    [Fact]
    public void CreateSerializesGameWideOptionsAndQuestionFieldsUsingCamelCase()
    {
        var definition = XorYGameSeed.Create();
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
    public void EveryQuestionHasValidAnswerAndExplanationIsOptional()
    {
        var questions = XorYGameSeed.Create().Configuration.GetProperty("questions");
        var hasQuestionWithoutExplanation = false;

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

        Assert.True(hasQuestionWithoutExplanation);
    }

    [Fact]
    public void CreateReturnsStableGameSeedIdentity()
    {
        var first = XorYGameSeed.Create();
        var second = XorYGameSeed.Create();

        Assert.Equal(first.Id, second.Id);
        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.Equal("X or Y", first.Title);
        Assert.False(string.IsNullOrWhiteSpace(first.Description));
        Assert.Equal("xor-y", first.TemplateKey);
    }
}
