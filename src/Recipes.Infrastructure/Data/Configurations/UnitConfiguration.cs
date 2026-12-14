using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Admin;

namespace Recipes.Infrastructure.Data.Configurations;

public class UnitConfiguration : BaseEntityConfiguration<Unit>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(e => e.Abbreviation)
            .HasMaxLength(10);

        builder.HasIndex(e => e.Name);
    }
}
