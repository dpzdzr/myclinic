namespace MyClinic.Frontend.Features.Availability.DTOs;

public record AvailabilityRuleDto(
        Guid Id,
        Guid DoctorId,
        int SlotMinutes,
        DayOfWeek Day,
        DateOnly StartDate,
        DateOnly EndDate,
        TimeOnly StartTime,
        TimeOnly EndTime
);