using ErrorOr;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Appointments.Errors;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Handlers.Features.Appointments.Extensions;
using MyClinic.Handlers.Features.Appointments.Responses;

namespace MyClinic.Handlers.Features.Appointments.Queries;

public sealed record class GetAppointmentByIdQuery(
    AppointmentId AppointmentId
);

public sealed class GetAppointmentByIdHandler(
    IAppointmentRepository appts
)
{
    private readonly IAppointmentRepository _appts = appts;

    public async Task<ErrorOr<AppointmentResponse>> HandleAsync(
        GetAppointmentByIdQuery query,
        CancellationToken ct
    )
    {
        var appt = await _appts.GetByIdAsync(query.AppointmentId, ct);

        if (appt is null)
            return AppointmentErrors.Appointment.NotFound;

        var response = appt.ToResponse();

        return response;
    }
}