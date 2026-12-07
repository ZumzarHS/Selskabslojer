using Microsoft.EntityFrameworkCore;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<GameSession> GameSessions => Set<GameSession>();

    public DbSet<SessionMember> SessionMembers => Set<SessionMember>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
