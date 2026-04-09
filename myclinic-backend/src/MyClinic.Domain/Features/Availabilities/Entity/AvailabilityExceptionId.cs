using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Availabilities.Entity;

public sealed record class AvailabilityExceptionId(Guid Value)
    : EntityId<AvailabilityExceptionId>(Value)
{
    public static ErrorOr<AvailabilityExceptionId> FromGuid(Guid value)
        => Create(value, g => new AvailabilityExceptionId(g));

    public static AvailabilityExceptionId New()
        => new(Guid.NewGuid());
}
