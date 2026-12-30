using Selskabslojer.Games.XorY.Configuration;
using Selskabslojer.Platform.Contracts.Games;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Selskabslojer.Games.XorY.SeedData;

public static class XorYGameSeed
{
    private static readonly Guid LaksVsHvalId = Guid.Parse("d6536321-745a-4f20-a2a8-ec931f36b2e3");
    private static readonly Guid TrumpVsMetteFId = Guid.Parse("C7B87A68-42FE-46DE-B3D8-780D44B0C2D9");
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static IReadOnlyCollection<GameSeedDefinition> Create()
    {
        return
        [
            LaksVsHval(),
            TrumpVsMetteF()
        ];
    }
    private static GameSeedDefinition LaksVsHval()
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
            LaksVsHvalId,
            "Laks eller Hval",
            "Et selskabsspil med spørgsmål, hvor spillerne vælger mellem svarmulighed X og Y.",
            "xor-y",
            JsonSerializer.SerializeToElement(configuration, SerializerOptions));
    }
    private static GameSeedDefinition TrumpVsMetteF()
    {
        var configuration = new XorYConfiguration(
            "Donald Trump",
            "Mette Frederiksen",
            [
                new("De har gjort mig mere hård. Ikke indeni. Men i debatterne.", "Y", "Nytårstalen 2026"),
                new("Det lyder nærmest som drejebogen for et avanceret realityshow.", "Y", "Folkemødet i juni efter ny regering"),
                new("Der er nogle, der lige nu stjæler barndommen fra vores børn. Tech-giganterne.", "Y", "Nytårstalen 2026"),
                new("Havde jeg små børn i dag, så ville jeg hellere have, at de røg, end at de var alene på sociale medier.", "Y", "Facebook-opslag - maj"),
                new("Selv lever jeg fint med min krop. Som sådan en nu er, når man er __ og nærmer sig __ år.", "Y", "Efter kommentar om hendes udseende og plastikkirurg."),
                new("Og jeg kan sagtens skelne mellem en kvinde og et stykke stof", "Y", "Facebook-opslag - november"),

                new("Jeg tror, Putin er klar til at indgå en aftale. Jeg tror, Ukraine er mindre klar til at indgå en aftale.", "X", "Fra interview med Reuters i januar."),
                new("Vi har aldrig bedt om noget, og vi har aldrig fået noget.", "X", "World Economic Forum, Davos – januar 2026"),
                new("Et stort, smukt stykke is. Det er svært at kalde det land. Det er et stort stykke is.", "X", "World Economic Forum, Davos – januar 2026"),
                new("Der er nogle områder i vores land, som er ekstremt korrupte.", "X", "Interview med NBC News - februar 2026"),
                new("Jeg bekymrer mig om det, men man er nødt til at lægge det fra sig, ellers ville man ikke kunne passe sit arbejde.", "X", "Interview med NBC News - februar 2026"),
                new("Somalia er ikke engang et land. De har ikke noget, der – på nogen måde – minder om et land. Og hvis det er et land, anses det for at være et af de absolut værste i verden.", "X", "Pressemøde i Det Hvide Hus – 20. januar 2026"),
                new("Jeg synes, han er et af de sødeste mennesker, jeg kender. Jeg ved godt, at jeg tager fejl om det. Det er jeg 100 procent sikker på.", "X", "G20 middag - december")

            ]);


        return new GameSeedDefinition(
            TrumpVsMetteFId,
            "Donald Trump vs Mette Frederiksen",
            "Gæt, hvem der står bag citaterne fra 2026 – Donald Trump eller Mette Frederiksen.",
            "xor-y",
            JsonSerializer.SerializeToElement(configuration, SerializerOptions));
    }
}
