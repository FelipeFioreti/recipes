using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Base;
using Recipes.Infrastructure.Data.Constants;

namespace Recipes.Infrastructure.Data.Configurations;

public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T>
    where T : BaseEntity
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.HasQueryFilter(QueryFilters.SoftDelete, e => e.DeletedAt == null);
        
        builder.Property(e => e.Uuid)
            .IsRequired()
            .HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(e => e.Uuid)
            .IsUnique();

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);
}
