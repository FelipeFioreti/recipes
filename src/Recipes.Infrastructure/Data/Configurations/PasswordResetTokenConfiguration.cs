using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Token;
using Recipes.Infrastructure.Data.Constants;

namespace Recipes.Infrastructure.Data.Configurations;

public class PasswordResetTokenConfiguration : BaseEntityConfiguration<PasswordResetToken>
{
    protected override void ConfigureEntity(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.ToTable("PasswordResetTokens");

        builder.HasQueryFilter(QueryFilters.ActiveUser, e => e.User != null && e.User.DeletedAt == null);

        builder.Property(e => e.TokenHash)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.ExpiresAt)
            .IsRequired();

        builder.Property(e => e.UserId)
            .IsRequired();

        builder.HasIndex(e => e.TokenHash)
            .IsUnique();

        builder.HasOne(r => r.User)
            .WithMany(u => u.PasswordResetTokens)
            .HasForeignKey(r => r.UserId);
    }
}
