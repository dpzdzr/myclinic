using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Domain.Features.Specializations.Repositories;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public sealed class DoctorSpecializationRepository(AppDbContext context)
    : IDoctorSpecializationRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(
        DoctorSpecialization ds,
        CancellationToken ct = default
    )
    {
        await _context.DoctorsSpecializations.AddAsync(ds, ct);
    }

    public async Task<IReadOnlyList<DoctorId>> GetDoctorsIdsBySpecializationId(
        SpecializationId sId,
        CancellationToken ct = default
    )
    {
        return await _context.DoctorsSpecializations
            .Where(ds => ds.SpecializationId == sId)
            .Select(ds => ds.DoctorId)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<DoctorSpecialization>> GetByDoctorIds(IEnumerable<DoctorId> ids, CancellationToken ct = default)
    {
        var idsList = ids.Distinct().ToList();

        return await _context.DoctorsSpecializations
            .Where(ds => idsList.Contains(ds.DoctorId))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<SpecializationId>> GetSpecializationsIdsByDoctorId(
        DoctorId dId,
        CancellationToken ct = default
    )
    {
        return await _context.DoctorsSpecializations
            .Where(ds => ds.DoctorId == dId)
            .Select(ds => ds.SpecializationId)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(DoctorSpecialization ds, CancellationToken ct = default)
    {
        var entity = await _context.DoctorsSpecializations
            .FindAsync([ds.DoctorId, ds.SpecializationId], ct);

        return entity is not null;
    }

    public void Delete(DoctorSpecialization ds)
    {
        _context.DoctorsSpecializations.Remove(ds); 
    }

    public Task<DoctorSpecialization?> GetById(
        DoctorId doctorId,
        SpecializationId specializationId,
        CancellationToken ct = default
    )
    {
        return _context.DoctorsSpecializations
            .FirstOrDefaultAsync(ds => ds.DoctorId == doctorId && ds.SpecializationId == specializationId, ct);
    }
}