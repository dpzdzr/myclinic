namespace MyClinic.Frontend.Features.Availability.DTOs;

public record AvailabilityExceptionCreateDto(
    DayOfWeek Day,
    DateOnly DateStart,
    DateOnly DateEnd,
    TimeOnly TimeStart,
    TimeOnly TimeEnd
);