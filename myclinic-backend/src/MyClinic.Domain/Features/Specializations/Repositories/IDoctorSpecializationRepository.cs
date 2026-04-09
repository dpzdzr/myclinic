using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Specializations.Entity;

namespace MyClinic.Domain.Features.Specializations.Repositories;

public interface IDoctorSpecializationRepository
{
    Task<DoctorSpecialization?> GetById(
        DoctorId doctorId,
        SpecializationId specializationId,
        CancellationToken ct = default
    );
    Task<IReadOnlyList<DoctorSpecialization>> GetByDoctorIds(
        IEnumerable<DoctorId> ids,
        CancellationToken ct = default
    );
    Task<IReadOnlyList<SpecializationId>> GetSpecializationsIdsByDoctorId(
        DoctorId dId,
        CancellationToken ct = default
    );
    Task<IReadOnlyList<DoctorId>> GetDoctorsIdsBySpecializationId(
        SpecializationId sId,
        CancellationToken ct = default
    );
    Task AddAsync(
        DoctorSpecialization ds,
        CancellationToken ct = default
    );

    Task<bool> ExistsAsync(
        DoctorSpecialization ds,
        CancellationToken ct = default
    );

    void Delete(DoctorSpecialization ds);
}