namespace MyClinic.Handlers.Features.AvailabilityExceptions.Responses;

public sealed record AvailabilityExceptionResponse(
    Guid Id,
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime
);