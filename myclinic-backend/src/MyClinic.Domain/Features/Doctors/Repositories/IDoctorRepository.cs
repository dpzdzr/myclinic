using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;

namespace MyClinic.Domain.Features.Doctors.Repositories;

public interface IDoctorRepository
{
    Task<Doctor?> GetDoctorById(DoctorId id, CancellationToken ct = default);
    Task<(IReadOnlyList<Doctor> Doctors, int TotalCount)> GetPagedAsync(
        int page, int pageSize,
        string? search, string? sortBy, bool? desc,
        CancellationToken ct = default
    );
    Task<IReadOnlyList<Doctor>> GetByIdsAsync(
        IEnumerable<DoctorId> ids,
        CancellationToken ct = default
    );
    Task AddAsync(Doctor doctor, CancellationToken ct = default);
    Task<bool> ExistsByIdAsync(DoctorId id, CancellationToken ct = default);
}