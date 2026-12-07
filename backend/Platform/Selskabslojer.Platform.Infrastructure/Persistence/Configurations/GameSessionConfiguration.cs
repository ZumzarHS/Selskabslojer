using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Infrastructure.Persistence.Configurations;

public sealed class GameSessionConfiguration : IEntityTypeConfiguration<GameSession>
{
    public void Configure(EntityTypeBuilder<GameSession> builder)
    {
        builder.ToTable("game_sessions");
        builder.HasKey(session => session.Id);

        builder.Property(session => session.SessionCode)
            .IsRequired()
            .HasMaxLength(16);
        builder.HasIndex(session => session.SessionCode)
            .IsUnique();

        builder.Property(session => session.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(session => session.TemplateKey)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(session => session.TemplateVersion)
            .IsRequired();
        builder.Property(session => session.ConfigurationSnapshot)
            .IsRequired()
            .HasColumnType("jsonb");
        builder.Property(session => session.State)
            .IsRequired()
            .HasColumnType("jsonb");
        builder.Property(session => session.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Game>()
            .WithMany()
            .HasForeignKey(session => session.GameId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(session => session.Members)
            .WithOne()
            .HasForeignKey(member => member.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(session => session.Members)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
