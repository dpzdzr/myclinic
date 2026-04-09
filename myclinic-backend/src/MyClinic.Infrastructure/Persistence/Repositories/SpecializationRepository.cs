using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public sealed class SpecializationRepository(AppDbContext context) : ISpecializationRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(Specialization specialization, CancellationToken ct = default)
    {
        await _context.Specializations.AddAsync(specialization, ct);
    }

    public async Task<bool> ExistsByIdAsync(SpecializationId id, CancellationToken ct = default)
    {
        return await _context.Specializations.AnyAsync(s => s.Id == id, ct);
    }

    public async Task<(IReadOnlyList<Specialization> Specializations, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.Specializations.AsQueryable();
        return await query.Paginate(page, pageSize, ct); 
    }

    public async Task<Specialization?> GetByIdAsync(SpecializationId id, CancellationToken ct = default)
    {
        return await _context.Specializations.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<Specialization>> GetByIdsAsync(IEnumerable<SpecializationId> ids, CancellationToken ct = default)
    {
        var idsList = ids.Distinct().ToList();
        return await _context.Specializations
            .Where(s => idsList.Contains(s.Id))
            .ToListAsync(ct);
    }
}