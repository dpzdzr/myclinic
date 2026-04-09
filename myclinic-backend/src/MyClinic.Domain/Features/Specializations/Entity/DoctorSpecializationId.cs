using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Specializations.Entity;

public sealed record class DoctorSpecializationId(Guid Value) : EntityId<DoctorSpecializationId>(Value)
{
    public static ErrorOr<DoctorSpecializationId> FromGuid(Guid value)
        => Create(value, g => new DoctorSpecializationId(value));

    public static DoctorSpecializationId New()
        => new(Guid.NewGuid());
}