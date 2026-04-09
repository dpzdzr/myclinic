using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityRules.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityRules;

public sealed record CreateAvailabilityRuleRequest(
    int Slots,
    DayOfWeek Day,
    DateOnly StartDate,
    DateOnly EndDate,
    TimeOnly StartTime,
    TimeOnly EndTime
);

public static class AddAvailabilityRuleEndpoint
{
    public static RouteGroupBuilder MapCreateAvailabilityRule(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            Guid doctorId,
            CreateAvailabilityRuleRequest req,
            CreateAvailabilityRuleHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var slotMinutesResult = SlotMinutes.Create(req.Slots);
            var weekdayResult = Weekday.Create(req.Day);
            var dateRangeResult = DateRange.Create(req.StartDate, req.EndDate);
            var timeRangeResult = TimeRange.Create(req.StartTime, req.EndTime);

            var errors = ErrorOrHelpers.CombineErrors(
                doctorIdResult,
                slotMinutesResult,
                dateRangeResult,
                timeRangeResult,
                weekdayResult
            );
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new CreateAvailabilityRuleCommand(
                doctorIdResult.Value,
                slotMinutesResult.Value,
                weekdayResult.Value,
                dateRangeResult.Value,
                timeRangeResult.Value
            );

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToCreated(ctx, id => $"/api/doctors/{doctorId}/rules/{id}");
        });

        return group;
    }
}