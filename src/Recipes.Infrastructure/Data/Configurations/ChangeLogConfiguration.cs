using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Recipes.Domain.Entities.Admin;

namespace Recipes.Infrastructure.Data.Configurations;

public class ChangeLogConfiguration : BaseEntityConfiguration<ChangeLog>
{
    protected override void ConfigureEntity(EntityTypeBuilder<ChangeLog> builder)
    {
        builder.ToTable("ChangeLogs");

        builder.Property(e => e.EntityUuid)
            .IsRequired();
        builder.Property(e => e.EntityType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(e => e.Change)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(500);
        builder.Property(e => e.OldValue)
            .HasColumnType("jsonb");
        builder.Property(e => e.NewValue)
            .HasColumnType("jsonb");

        builder.HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId);

        builder.HasIndex(e => new { e.EntityType, e.EntityUuid });
    }
}
