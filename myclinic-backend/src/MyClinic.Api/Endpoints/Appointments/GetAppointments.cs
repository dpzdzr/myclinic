using ErrorOr;
using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Handlers.Features.Appointments.Queries;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Appointments;

internal static class GetAppointmentsEndpoint
{
    internal static RouteGroupBuilder MapGetAppointments(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            Guid? doctorId,
            Guid? patientId,
            DateOnly? from,
            DateOnly? to,
            bool? desc,
            GetAppointmentsHandler handler,
            HttpContext ctx,
            CancellationToken ct,
            int page = 1,
            int pageSize = 10
        ) =>
        {   
            DoctorId? doctorIdValue = null;
            PatientId? patientIdValue = null;

            if (doctorId is not null)
            {
                var doctorIdResult = DoctorId.FromGuid(doctorId);
                if (doctorIdResult.IsError)
                    return doctorIdResult.Errors.ToProblemHttpResult(ctx);

                doctorIdValue = doctorIdResult.Value;
            }
            if (patientId is not null)
            {
                var patientIdResult = PatientId.FromGuid(patientId);
                if (patientIdResult.IsError)
                    return patientIdResult.Errors.ToProblemHttpResult(ctx);

                patientIdValue = patientIdResult.Value;
            }

            var query = new GetAppointmentsQuery(
                doctorIdValue,
                patientIdValue,
                page,
                pageSize,
                from,
                to,
                desc
            );

            var results = await handler.HandleAsync(query, ct);

            return results.ToHttpResult(ctx);
        });

        return group;
    }
}