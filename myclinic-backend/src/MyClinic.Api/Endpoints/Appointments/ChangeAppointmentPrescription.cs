using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Appointments.ValueObjects;
using MyClinic.Handlers.Features.Appointments.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Appointments;

public sealed record ChangeAppointmentPrescriptionRequest(string Text);

internal static class ChangeAppointmentPrescriptionEndpoint
{
    internal static RouteGroupBuilder MapChangeAppointmentPrescription(
        this RouteGroupBuilder group
    )
    {
        group.MapPut("/{id}/prescription", async (
            Guid id,
            ChangeAppointmentPrescriptionRequest request,
            ChangeAppointmentPrescriptionHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var appointmentIdOrError = AppointmentId.FromGuid(id);
            var prescriptionOrError = Prescription.Create(request.Text);
            var errors = ErrorOrHelpers.CombineErrors(appointmentIdOrError, prescriptionOrError);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new ChangeAppointmentPrescriptionCommand(
                appointmentIdOrError.Value, prescriptionOrError.Value);

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}