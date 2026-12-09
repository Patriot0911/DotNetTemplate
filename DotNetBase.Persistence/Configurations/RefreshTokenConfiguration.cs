using DotNetBase.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotNetBase.Persistence.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            builder.Property(t => t.TokenHash)
                .IsRequired()
                .HasMaxLength(64);
            builder.HasIndex(t => t.TokenHash)
                .IsUnique();

            builder.Property(t => t.ReplacedByTokenHash)
                .HasMaxLength(64);

            builder.Property(t => t.RevokedReason)
                .HasConversion<string>()
                .HasMaxLength(32);

            builder.HasIndex(t => t.FamilyId);
            builder.HasIndex(t => t.UserId);
        }
    }
}
