using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Handlers.Features.AvailabilityExceptions.Responses;

namespace MyClinic.Handlers.Features.AvailabilityExceptions.Extensions;

internal static class AvailabilityExceptionExtensions
{
    internal static AvailabilityExceptionResponse ToResponse(
        this AvailabilityException exception
    )
    {
        return new AvailabilityExceptionResponse(
            exception.Id.Value,
            exception.DoctorId.Value,
            exception.DayOfWeek.Day,
            exception.DateRange.Start,
            exception.DateRange.End,
            exception.TimeRange.Start,
            exception.TimeRange.End
        );
    }
}