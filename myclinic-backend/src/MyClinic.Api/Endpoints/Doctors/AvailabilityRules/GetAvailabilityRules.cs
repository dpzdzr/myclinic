using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityRules.Queries;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityRules;

public static class GetAvailabilityRulesEndpoint
{
    public static RouteGroupBuilder MapGetAvailabilityRules(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            Guid doctorId,
            int page,
            int pageSize,
            DateOnly? fromDate,
            DateOnly? toDate,
            DayOfWeek? day,
            bool? desc,
            GetAvailabilityRulesHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            if (doctorIdResult.IsError)
                return doctorIdResult.ToHttpResult(ctx);

            var query = new GetAvailabilityRulesQuery(
                doctorIdResult.Value,
                page,
                pageSize,
                fromDate,
                toDate,
                day,
                desc
            );

            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }

}