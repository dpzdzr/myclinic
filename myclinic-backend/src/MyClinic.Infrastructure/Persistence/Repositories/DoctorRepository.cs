using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public sealed class DoctorRepository(AppDbContext context): IDoctorRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(
        Doctor doctor,
        CancellationToken ct = default
    )
    {
        await _context.Doctors.AddAsync(doctor, ct);
    }

    public async Task<bool> ExistsByIdAsync(
        DoctorId id,
        CancellationToken ct = default
    )
    {
        return await _context.Doctors.AnyAsync(d => d.Id == id, ct);
    }

    public async Task<IReadOnlyList<Doctor>> GetByIdsAsync(IEnumerable<DoctorId> ids, CancellationToken ct = default)
    {
        var idsList = ids.Distinct().ToList();

        return await _context.Doctors
            .Where(d => idsList.Contains(d.Id))
            .ToListAsync(ct);
    }

    public async Task<Doctor?> GetDoctorById(
        DoctorId id,
        CancellationToken ct = default
    )
    {
        return await _context.Doctors.FindAsync([id], ct);
    }

    public async Task<(IReadOnlyList<Doctor> Doctors, int TotalCount)> GetPagedAsync(
        int page, int pageSize,
        string? search, string? sortBy, bool? desc,
        CancellationToken ct = default
    )
    {
        var query = _context.Doctors.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(d =>
                d.FullName.First.Contains(search) ||
                (d.FullName.Second != null && d.FullName.Second.Contains(search)) ||
                d.FullName.Last.Contains(search) ||
                d.License.Value.Contains(search));

        return await query.Paginate(page, pageSize, ct);
    }
}