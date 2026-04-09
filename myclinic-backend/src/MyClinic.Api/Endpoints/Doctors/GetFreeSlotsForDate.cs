using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.Doctors.Queries;

namespace MyClinic.Api.Endpoints.Doctors;

public static class GetFreeSlotsForDateEndpoint
{
    public static RouteGroupBuilder MapGetFreeSlotsForDate(this RouteGroupBuilder group)
    {
        group.MapGet("/{doctorId:guid}/slots", async (
            Guid doctorId,
            DateOnly date,
            HttpContext ctx,
            GetFreeSlotsForDateHandler handler,
            CancellationToken ct) =>
        {
            var doctorIdOrError = DoctorId.FromGuid(doctorId);
            if (doctorIdOrError.IsError)
                return doctorIdOrError.Errors.ToProblemHttpResult(ctx);

            var query = new GetFreeSlotsForDateQuery(doctorIdOrError.Value, date);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}