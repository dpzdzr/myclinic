using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.ValueObjects;

namespace MyClinic.Domain.Features.Patients.Repositories;

public interface IPatientRepository
{
    Task<bool> ExistsByPeselAsync(Pesel pesel, CancellationToken ct = default);
    Task<Patient?> GetByIdAsync(PatientId id, CancellationToken ct = default);
    Task<Patient?> GetByPeselAsync(Pesel pesel, CancellationToken ct = default);
    Task<IReadOnlyList<Patient>> GetByIdsAsync(
        IEnumerable<PatientId> ids,
        CancellationToken ct = default
    );
    Task<(IReadOnlyList<Patient> Patients, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        string? sortBy,
        bool? desc,
        CancellationToken ct = default
    );
    Task AddAsync(Patient patient, CancellationToken ct = default);
    Task<bool> ExistsByIdAsync(PatientId id, CancellationToken ct = default);
}