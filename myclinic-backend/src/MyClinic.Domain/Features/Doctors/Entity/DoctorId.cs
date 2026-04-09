using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Doctors.Entity;

public sealed record class DoctorId(Guid Value) : EntityId<DoctorId>(Value)
{
    public static ErrorOr<DoctorId> FromGuid(Guid value)
        => Create(value, g => new DoctorId(g));

    public static ErrorOr<DoctorId> FromGuid(Guid? value)
        => Create(value, g => new DoctorId(g));

    public static DoctorId New()
        => new(Guid.NewGuid());
}