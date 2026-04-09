namespace MyClinic.Frontend.Features.Availability.DTOs;

public record AvailabilityRuleCreateDto(
    int Slots,
    DayOfWeek Day,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime    
);