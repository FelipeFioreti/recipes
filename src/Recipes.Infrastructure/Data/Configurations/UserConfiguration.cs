using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Enums;
using Recipes.Domain.Entities.Users;

namespace Recipes.Infrastructure.Data.Configurations;

public class UserConfiguration : BaseEntityConfiguration<User>
{
    protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(e => e.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(e => e.Role)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue(Roles.USER);

        builder.HasIndex(u => u.Name);
        builder.HasIndex(u => u.Email)
            .IsUnique();
    }
}
