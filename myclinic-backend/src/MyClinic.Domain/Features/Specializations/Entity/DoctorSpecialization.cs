using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Domain.Features.Specializations.Entity;

public sealed class DoctorSpecialization : AuditableEntity
{
    public DoctorId DoctorId { get; private set; } = null!;
    public SpecializationId SpecializationId { get; private set; } = null!;

    private DoctorSpecialization() { }
    private DoctorSpecialization(
        DoctorId dId,
        SpecializationId sId
    )
        => (DoctorId, SpecializationId) = (dId, sId);

    public static DoctorSpecialization Create(DoctorId dId, SpecializationId sId)
        => new(dId, sId);
}