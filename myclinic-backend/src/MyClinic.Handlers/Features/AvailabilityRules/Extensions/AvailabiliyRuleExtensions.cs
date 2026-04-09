using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Handlers.Features.AvailabilityRules.Responses;

namespace MyClinic.Handlers.Features.AvailabilityRules.Extensions;

internal static class AvailabilityRuleExtensions
{
    internal static AvailabilityRuleResponse ToResponse(
        this AvailabilityRule rule
    )
    {
        return new AvailabilityRuleResponse(
            rule.Id.Value,
            rule.DoctorId.Value,
            rule.SlotMinutes.Value,
            rule.DayOfWeek.Day,
            rule.DateRange.Start,
            rule.DateRange.End,
            rule.TimeRange.Start,
            rule.TimeRange.End
        );
    }

}