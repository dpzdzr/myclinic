using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Appointments.ValueObjects;
using MyClinic.Handlers.Features.Appointments.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Appointments;

public sealed record class ChangeAppointmentStatusRequest(string Status);

internal static class ChangeAppointmentStatusEndpoint
{
    internal static RouteGroupBuilder MapChangeAppointmentStatus(this RouteGroupBuilder group)
    {
        group.MapPut("/{id}/status", async (
            Guid id,
            ChangeAppointmentStatusRequest request,
            ChangeAppointmentStatusHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var idResult = AppointmentId.FromGuid(id);
            var statusResult = AppointmentStatus.Parse(request.Status);

            var errors = ErrorOrHelpers.CombineErrors(idResult, statusResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new ChangeAppointmentStatusCommand(idResult.Value, statusResult.Value);

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}