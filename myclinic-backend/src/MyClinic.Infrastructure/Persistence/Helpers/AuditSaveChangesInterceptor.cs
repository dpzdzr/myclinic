using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MyClinic.Domain.Common;

namespace MyClinic.Infrastructure.Persistence.Helpers;

public class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken ct = default
    )
    {
        var dbContext = eventData.Context;
        if (dbContext is null) return base.SavingChangesAsync(eventData, result, ct);

        var entries = dbContext.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified || e.State == EntityState.Added);

        var now = DateTime.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.Entity is AuditableEntity auditable)
            {
                if (entry.State == EntityState.Added)
                {
                    auditable.CreatedAt = now;
                    auditable.LastModifiedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    auditable.LastModifiedAt = now;
                }
            }
        }

        return base.SavingChangesAsync(eventData, result, ct);
    }
}