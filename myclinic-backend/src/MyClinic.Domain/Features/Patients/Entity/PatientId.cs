using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Patients.Entity;

public sealed record class PatientId(Guid Value) : EntityId<PatientId>(Value)
{
    public static ErrorOr<PatientId> FromGuid(Guid value)
        => Create(value, g => new PatientId(g));

    public static ErrorOr<PatientId> FromGuid(Guid? value)
        => Create(value, g => new PatientId(g));

    public static PatientId New()
        => new(Guid.NewGuid());
}