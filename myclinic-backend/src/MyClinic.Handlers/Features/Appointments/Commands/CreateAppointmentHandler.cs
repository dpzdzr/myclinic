using ErrorOr;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Appointments.Errors;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Domain.Features.Appointments.ValueObjects;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Appointments.Commands;

public sealed record class CreateAppointmentCommand(
    DoctorId DoctorId,
    PatientId PatientId,
    DateTimeRange Range
);

public sealed class CreateAppointmentHandler(
    IAppointmentRepository appointments,
    IDoctorRepository doctors,
    IPatientRepository patients,
    IAvailabilityRuleRepository rules,
    IAvailabilityExceptionRepository exceptions,
    IUnitOfWork uow
)
{
    private readonly IAppointmentRepository _appointments = appointments;
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IPatientRepository _patients = patients;
    private readonly IAvailabilityRuleRepository _rules = rules;
    private readonly IAvailabilityExceptionRepository _exceptions = exceptions;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Guid>> HandleAsync(
        CreateAppointmentCommand cmd,
        CancellationToken ct
    )
    {
        if (!await _doctors.ExistsByIdAsync(cmd.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        if (!await _patients.ExistsByIdAsync(cmd.PatientId, ct))
            return PatientErrors.Patient.NotFoundById;

        var appointment = Appointment.Create(cmd.DoctorId, cmd.PatientId, cmd.Range);

        var rule = await _rules.GetByDoctorAndDateTimeRange(
            appointment.DoctorId,
            appointment.DateTimeRange.Start,
            appointment.DateTimeRange.End,
            ct
        );

        if (rule is null)
            return AppointmentErrors.Doctor.DoctorNotAvailable;

        var exception = await _exceptions.GetyByDoctorIdAndDateTimeRange(
            appointment.DoctorId,
            appointment.DateTimeRange.Start,
            appointment.DateTimeRange.End,
            ct
        );

        if (exception is not null)
            return AppointmentErrors.Doctor.DoctorNotAvailable;

        if (!FitsIntoSlots(appointment, rule))
            return AppointmentErrors.Scheduling.InvalidSlot;

        if (await _appointments.HasOverlapForDoctorAsync(appointment, ct))
            return AppointmentErrors.Scheduling.DoctorCollision;
        if (await _appointments.HasOverlapForPatientAsync(appointment, ct))
            return AppointmentErrors.Scheduling.PatientCollision;

        await _appointments.AddAsync(appointment, ct);
        await _uow.SaveChangesAsync(ct);

        return appointment.Id.Value;
    }
    
    private static bool FitsIntoSlots(Appointment appointment, AvailabilityRule rule)
    {
        var start = appointment.DateTimeRange.Start;
        var end = appointment.DateTimeRange.End;

        var durationMinutes = (int)(end - start).TotalMinutes;
        var slotLength = rule.SlotMinutes.Value;

        if (durationMinutes <= 0 || durationMinutes % slotLength != 0)
            return false;

        var ruleStart = rule.TimeRange.Start;
        var startTime = TimeOnly.FromDateTime(start);

        var diff = startTime.ToTimeSpan() - ruleStart.ToTimeSpan();
        var diffMinutes = (int)diff.TotalMinutes;

        if (diffMinutes < 0 || diffMinutes % slotLength != 0)
            return false;

        return true;
    }
}