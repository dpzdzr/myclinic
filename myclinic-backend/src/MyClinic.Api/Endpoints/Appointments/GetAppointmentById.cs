using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Handlers.Features.Appointments.Queries;

namespace MyClinic.Api.Endpoints.Appointments;

internal static class GetAppointmentByIdEndpoint
{
    internal static RouteGroupBuilder MapGetAppointmentById(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", async (
            Guid id,
            GetAppointmentByIdHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var apptIdResult = AppointmentId.FromGuid(id);
            if (apptIdResult.IsError)
                return apptIdResult.Errors.ToProblemHttpResult(ctx);

            var query = new GetAppointmentByIdQuery(apptIdResult.Value);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}