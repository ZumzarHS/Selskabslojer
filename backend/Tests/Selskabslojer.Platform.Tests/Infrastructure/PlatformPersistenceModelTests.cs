using Microsoft.EntityFrameworkCore;
using Selskabslojer.Platform.Domain.Entities;
using Selskabslojer.Platform.Infrastructure.Persistence;

namespace Selskabslojer.Platform.Tests.Infrastructure;

public class PlatformPersistenceModelTests
{
    [Fact]
    public void ModelUsesJsonbAndEnforcesUniqueSessionCodeAndHostPerSession()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=platform;Username=test;Password=test")
            .Options;
        using var context = new AppDbContext(options);

        var game = context.Model.FindEntityType(typeof(Game))!;
        var session = context.Model.FindEntityType(typeof(GameSession))!;
        var member = context.Model.FindEntityType(typeof(SessionMember))!;

        Assert.Equal("jsonb", game.FindProperty(nameof(Game.Configuration))!.GetColumnType());
        Assert.Equal("jsonb", session.FindProperty(nameof(GameSession.ConfigurationSnapshot))!.GetColumnType());
        Assert.Equal("jsonb", session.FindProperty(nameof(GameSession.State))!.GetColumnType());
        Assert.Contains(session.GetIndexes(), index =>
            index.IsUnique && index.Properties.Select(property => property.Name)
                .SequenceEqual([nameof(GameSession.SessionCode)]));
        Assert.Contains(member.GetIndexes(), index =>
            index.IsUnique && index.GetFilter() == "\"Role\" = 'Host'");
    }
}
