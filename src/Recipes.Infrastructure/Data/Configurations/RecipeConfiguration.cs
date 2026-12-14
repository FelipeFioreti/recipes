using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Recipes;

namespace Recipes.Infrastructure.Data.Configurations;

public class RecipeConfiguration : BaseEntityConfiguration<Recipe>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipes");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(e => e.Description)
            .HasMaxLength(2000);
        builder.Property(e => e.UserId)
            .IsRequired();
        builder.Property(e => e.CategoryId)
            .IsRequired();
        builder.HasOne(r => r.User)
            .WithMany(u => u.Recipes)
            .HasForeignKey(r => r.UserId);
        builder.HasOne(r => r.Category)
            .WithMany(u => u.Recipes)
            .HasForeignKey(r => r.CategoryId);

        builder.HasIndex(e => e.Name);
        builder.HasIndex(e => e.Description);
    }
}
