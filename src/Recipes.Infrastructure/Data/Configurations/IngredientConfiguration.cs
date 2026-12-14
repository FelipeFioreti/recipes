using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Recipes;

namespace Recipes.Infrastructure.Data.Configurations;

public class IngredientConfiguration : BaseEntityConfiguration<Ingredient>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("Ingredients");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(e => e.Quantity)
            .HasPrecision(18, 2)
            .IsRequired();
        builder.Property(e => e.RecipeId)
            .IsRequired();
        builder.Property(e => e.UnitId)
            .IsRequired();

        builder.HasOne(e => e.Recipe)
            .WithMany(recipe => recipe.Ingredients)
            .HasForeignKey(e => e.RecipeId);
        builder.HasOne(e => e.Unit)
            .WithMany()
            .HasForeignKey(e => e.UnitId);

        builder.HasIndex(e => e.Name);
    }
}
