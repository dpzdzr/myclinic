using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityExceptions.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityExceptions;

public sealed record class CreateAvailabilityExceptionRequest(
    DayOfWeek Day,
    DateOnly DateStart,
    DateOnly DateEnd,
    TimeOnly TimeStart,
    TimeOnly TimeEnd
);

public static class CreateAvailabilityExceptionEndpoint
{
    public static RouteGroupBuilder MapCreateAvailabilityException(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            Guid doctorId,
            CreateAvailabilityExceptionRequest req,
            CreateAvailabilityExceptionHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var weekdayResult = Weekday.Create(req.Day);
            var dateRangeResult = DateRange.Create(req.DateStart, req.DateEnd);
            var timeRangeResult = TimeRange.Create(req.TimeStart, req.TimeEnd);

            var errors = ErrorOrHelpers.CombineErrors(
                doctorIdResult,
                weekdayResult,
                dateRangeResult,
                timeRangeResult
            );

            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new CreateAvailabilityExceptionCommand(
                doctorIdResult.Value,
                weekdayResult.Value,
                dateRangeResult.Value,
                timeRangeResult.Value
            );

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToCreated(ctx, id => $"/api/doctors/{doctorId}/exceptions/{id}");

        });

        return group;
    }
}