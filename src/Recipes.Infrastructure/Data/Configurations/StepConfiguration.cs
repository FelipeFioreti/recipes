using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Recipes;

namespace Recipes.Infrastructure.Data.Configurations;

public class StepConfiguration : BaseEntityConfiguration<Step>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Step> builder)
    {
        builder.ToTable("Steps");

        builder.Property(e => e.Position)
            .IsRequired();
        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(2000);
        builder.Property(e => e.RecipeId)
            .IsRequired();

        builder.HasOne(e => e.Recipe)
            .WithMany(recipe => recipe.Steps)
            .HasForeignKey(e => e.RecipeId);

        builder.HasIndex(e => new { e.RecipeId, e.Position });
    }
}
