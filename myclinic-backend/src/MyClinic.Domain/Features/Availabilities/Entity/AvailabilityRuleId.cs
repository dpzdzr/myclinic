using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Availabilities.Entity;

public sealed record class AvailabilityRuleId(Guid Value)
    : EntityId<AvailabilityRuleId>(Value)
{
    public static ErrorOr<AvailabilityRuleId> FromGuid(Guid value)
        => Create(value, g => new AvailabilityRuleId(value));

    public static AvailabilityRuleId New()
        => new(Guid.NewGuid());
}