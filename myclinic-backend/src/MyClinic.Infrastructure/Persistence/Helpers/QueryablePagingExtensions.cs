using Microsoft.EntityFrameworkCore;

namespace MyClinic.Infrastructure.Persistence.Helpers;

public static class QueryablePagingExtensions
{
    public static async Task<(List<T>, int)> Paginate<T>(this IQueryable<T> query, int page, int pageSize, CancellationToken ct = default)
    {
        var skip = (page - 1) * pageSize;
        var items = await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(ct);
        var totalCount = await query.CountAsync(ct);

        return (items, totalCount);
    }
}

