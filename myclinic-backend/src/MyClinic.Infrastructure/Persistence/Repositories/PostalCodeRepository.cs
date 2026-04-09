using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public class PostalCodeRespository(AppDbContext context) : IPostalCodeRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(PostalCode postalCode, CancellationToken ct = default)
    {
        await _context.AddAsync(postalCode, ct);
    }

    public async Task<bool> ExistsAsync(PostalCodeId id, CancellationToken ct = default)
    {
        return await _context.PostalCodes.AnyAsync(pc => pc.Id == id, ct);
    }

    public async Task<PostalCode?> GetByIdAsync(PostalCodeId id, CancellationToken ct = default)
    {
        return await _context.PostalCodes.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<PostalCode>> GetByIdsAsync(IEnumerable<PostalCodeId> ids, CancellationToken ct = default)
    {
        var idsList = ids.Distinct().ToList();

        return await _context.PostalCodes
            .Where(p => idsList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task<(IReadOnlyList<PostalCode> PostalCodes, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search, string? sortBy, bool? desc, CancellationToken ct = default)
    {
        var query = _context.PostalCodes.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(pc =>
                pc.City.Value.Contains(search) ||
                pc.Code.Value.Contains(search));

        return await query.Paginate(page, pageSize, ct);
    }
}