using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.Patients.ValueObjects;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public sealed class PatientRepository(AppDbContext db) : IPatientRepository
{
    private readonly AppDbContext _db = db;

    public async Task AddAsync(Patient patient, CancellationToken ct = default)
    {
        await _db.Patients.AddAsync(patient, ct);
    }

    public async Task<bool> ExistsByIdAsync(PatientId id, CancellationToken ct = default)
    {
        return await _db.Patients.AnyAsync(p => p.Id == id, ct);
    }

    public async Task<bool> ExistsByPeselAsync(Pesel pesel, CancellationToken ct = default)
    {
        return await _db.Patients.AnyAsync(p => p.Pesel.Value == pesel.Value, ct);
    }

    public async Task<Patient?> GetByIdAsync(PatientId id, CancellationToken ct = default)
    {
        return await _db.Patients.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<Patient>> GetByIdsAsync(
        IEnumerable<PatientId> ids,
        CancellationToken ct = default
    )
    {
        var idsList = ids.Distinct().ToList();

        return await _db.Patients
            .Where(p => idsList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task<Patient?> GetByPeselAsync(Pesel pesel, CancellationToken ct = default)
    {
        return await _db.Patients.Where(p => p.Pesel.Value == pesel.Value).FirstOrDefaultAsync(ct);
    }

    public async Task<(IReadOnlyList<Patient> Patients, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool? desc,
        CancellationToken ct = default)
    {
        var query = _db.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();

            query = query.Where(p =>
                p.FullName.First.ToLower().Contains(search) ||
                (p.FullName.Second != null && p.FullName.Second.ToLower().Contains(search)) ||
                p.FullName.Last.ToLower().Contains(search) ||
                p.Pesel.Value.ToLower().Contains(search));
        }

        return await query.Paginate(page, pageSize, ct);
    }
}