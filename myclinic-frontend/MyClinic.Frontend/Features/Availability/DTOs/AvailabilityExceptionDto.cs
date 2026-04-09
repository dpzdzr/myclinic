namespace MyClinic.Frontend.Features.Availability.DTOs;

public record AvailabilityExceptionDto(
    Guid Id,
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime
);