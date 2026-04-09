using ErrorOr;
using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityExceptions.Queries;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityExceptions;

public static class GetAvailabilityExceptionsEndpoint
{
    public static RouteGroupBuilder MapGetAvailabilityExceptions(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            Guid doctorId,
            int page,
            int pageSize,
            DateOnly? fromDate,
            DateOnly? toDate,
            DayOfWeek? day,
            bool? desc,
            GetAvailabilityExceptionsHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            if (doctorIdResult.IsError)
                return doctorIdResult.ToHttpResult(ctx);

            var query = new GetAvailabilityExceptionsQuery(
                doctorIdResult.Value,
                page,
                pageSize,
                fromDate,
                toDate,
                day,
                desc
            );

            var items = await handler.HandleAsync(query, ct);

            return items.ToHttpResult(ctx);
        });
        
        return group;
    }
}