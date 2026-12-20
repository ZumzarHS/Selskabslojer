using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Selskabslojer.Platform.Domain.Entities;

namespace Selskabslojer.Platform.Infrastructure.Persistence.Configurations;

public sealed class SessionMemberConfiguration : IEntityTypeConfiguration<SessionMember>
{
    public void Configure(EntityTypeBuilder<SessionMember> builder)
    {
        builder.ToTable("session_members");
        builder.HasKey(member => member.Id);

        builder.Property(member => member.Id)
            .ValueGeneratedNever();
        builder.Property(member => member.DisplayName)
            .IsRequired()
            .HasMaxLength(80);
        builder.Property(member => member.TokenHash)
            .IsRequired()
            .HasMaxLength(256);
        builder.Property(member => member.Role)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(member => member.ConnectionStatus)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(member => member.JoinedAtUtc)
            .IsRequired();
        builder.Property(member => member.LastSeenAtUtc)
            .IsRequired();

        builder.HasIndex(member => member.SessionId)
            .IsUnique()
            .HasFilter("\"Role\" = 'Host'");

    }
}
