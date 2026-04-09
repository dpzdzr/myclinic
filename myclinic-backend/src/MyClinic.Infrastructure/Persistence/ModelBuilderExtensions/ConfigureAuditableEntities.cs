using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Common;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class AuditableEntityConfiguration
{
    public static ModelBuilder ConfigureAuditableEntities(this ModelBuilder modelBuilder)
    {
        var auditableType = typeof(AuditableEntity);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (clrType is null)
                continue;

            if (!auditableType.IsAssignableFrom(clrType))
                continue;

            if (entityType.IsOwned())
                continue;

            var entityBuilder = modelBuilder.Entity(clrType);

            entityBuilder.Property<DateTime>(nameof(AuditableEntity.CreatedAt))
                .HasColumnName("created_at")
                .IsRequired();

            entityBuilder.Property<DateTime>(nameof(AuditableEntity.LastModifiedAt))
                .HasColumnName("last_modified_at")
                .IsRequired();
        }

        return modelBuilder;
    }
}