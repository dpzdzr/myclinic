using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Specializations.Entity;

public sealed record class SpecializationId(Guid Value) : EntityId<SpecializationId>(Value)
{
    public static ErrorOr<SpecializationId> FromGuid(Guid value)
        => Create(value, g => new SpecializationId(g));

    public static ErrorOr<SpecializationId> FromGuid(Guid? value)
        => Create(value, g => new SpecializationId(g));

    public static SpecializationId New()
        => new(Guid.NewGuid());
}