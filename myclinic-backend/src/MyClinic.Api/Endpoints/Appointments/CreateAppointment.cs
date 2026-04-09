using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Appointments.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Handlers.Features.Appointments.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Appointments;

public sealed record class CreateAppointmentRequest(
    Guid DoctorId,
    Guid PatientId,
    DateTime Start,
    DateTime End
);

internal static class CreateAppointmentEndpoint
{
    internal static RouteGroupBuilder MapCreateAppointment(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            CreateAppointmentRequest req,
            CreateAppointmentHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(req.DoctorId);
            var patientIdResult = PatientId.FromGuid(req.PatientId);
            var dateTimeRangeResult = DateTimeRange.Create(req.Start, req.End);

            var errors = ErrorOrHelpers.CombineErrors(
                doctorIdResult,
                patientIdResult,
                dateTimeRangeResult
            );
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new CreateAppointmentCommand(
                doctorIdResult.Value,
                patientIdResult.Value,
                dateTimeRangeResult.Value
            );

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToCreated(ctx, id => $"/api/appointments/{id}");
        });

        return group;
    }
}