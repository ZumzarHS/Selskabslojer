using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Infrastructure.Persistence.Configurations;

public sealed class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("games");
        builder.HasKey(game => game.Id);

        builder.Property(game => game.Title)
            .IsRequired()
            .HasMaxLength(200);
        builder.Property(game => game.Description)
            .IsRequired()
            .HasMaxLength(2000);
        builder.Property(game => game.TemplateKey)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(game => game.Configuration)
            .IsRequired()
            .HasColumnType("jsonb");
        builder.Property(game => game.Visibility)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(game => game.CreatedAtUtc)
            .IsRequired();
    }
}
