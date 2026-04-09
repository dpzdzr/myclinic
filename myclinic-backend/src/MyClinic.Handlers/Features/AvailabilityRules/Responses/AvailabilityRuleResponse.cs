namespace MyClinic.Handlers.Features.AvailabilityRules.Responses;

public sealed record AvailabilityRuleResponse(
    Guid Id,
    Guid DoctorId,
    int SlotMinutes,
    DayOfWeek Day,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime
);