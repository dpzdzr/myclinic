using ErrorOr;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Appointments.Errors;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Domain.Features.Appointments.ValueObjects;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Appointments.Commands;

public sealed record class ChangeAppointmentStatusCommand(
    AppointmentId Id,
    AppointmentStatus Status
);

public sealed class ChangeAppointmentStatusHandler(
    IAppointmentRepository appts,
    IUnitOfWork uow
)
{
    private readonly IAppointmentRepository _appts = appts;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Updated>> HandleAsync(
       ChangeAppointmentStatusCommand cmd,
       CancellationToken ct
    )
    {
        var appt = await _appts.GetByIdAsync(cmd.Id, ct);

        if (appt is null)
            return AppointmentErrors.Appointment.NotFound;

        appt.ChangeStatus(cmd.Status);

        await _uow.SaveChangesAsync(ct);

        return Result.Updated;
    }
}