using System.Text.Json;
using System.Text.Json.Serialization;
using Selskabslojer.Platform.Contracts.Games;

namespace Selskabslojer.Games.XorY.SeedData;

public static class XorYGameSeed
{
    private static readonly Guid SeedId = Guid.Parse("d6536321-745a-4f20-a2a8-ec931f36b2e3");
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static GameSeedDefinition Create()
    {
        var configuration = new XorYConfiguration(
            "Laks",
            "Hval",
            [
                new("Hvilken af de to er et pattedyr?", "Y",
                    "Hvaler er pattedyr og trækker vejret med lunger."),
                new("Hvilken af de to kan købes i et dansk supermarked?", "X"),
                new("Hvilken af de to trækker vejret ved hjælp af gæller?", "X"),
                new("Hvilken af de to føder levende unger?", "Y")
            ]);

        return new GameSeedDefinition(
            SeedId,
            "X or Y",
            "Et selskabsspil med spørgsmål, hvor spillerne vælger mellem svarmulighed X og Y.",
            "xor-y",
            JsonSerializer.SerializeToElement(configuration, SerializerOptions));
    }

    private sealed record XorYConfiguration(
    string OptionX,
    string OptionY,
    IReadOnlyList<XorYQuestion> Questions);

    private sealed record XorYQuestion(
        string Text,
        string CorrectAnswer,
        string? Explanation = null);
}
