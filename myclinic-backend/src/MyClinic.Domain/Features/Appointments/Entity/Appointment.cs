using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Appointments.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;

namespace MyClinic.Domain.Features.Appointments.Entity;

public sealed class Appointment : AuditableEntity
{
    public AppointmentId Id { get; private set; } = null!;
    public DoctorId DoctorId { get; private set; } = null!;
    public PatientId PatientId { get; private set; } = null!;
    public DateTimeRange DateTimeRange { get; private set; } = null!;
    public Prescription? Prescription { get; private set; } = null;
    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Scheduled;

    private Appointment() { }
    private Appointment(
        AppointmentId id,
        DoctorId doctorId,
        PatientId patientId,
        DateTimeRange dateTimeRange,
        Prescription? prescription,
        AppointmentStatus status
    )
        => (Id, DoctorId, PatientId, DateTimeRange, Prescription, Status) =
            (id, doctorId, patientId, dateTimeRange, prescription, status);
    
    private Appointment(
        AppointmentId id,
        DoctorId doctorId,
        PatientId patientId,
        DateTimeRange dateTimeRange
    )
        => (Id, DoctorId, PatientId, DateTimeRange) =
            (id, doctorId, patientId, dateTimeRange);

    public static Appointment Create(
        DoctorId doctorId,
        PatientId patientId,
        DateTimeRange dateTimeRange,
        Prescription prescription,
        AppointmentStatus status
    )
        => new(AppointmentId.New(), doctorId, patientId, dateTimeRange, prescription, status);

    public static Appointment Create(
        DoctorId doctorId,
        PatientId patientId,
        DateTimeRange dateTimeRange
    )
        => new(AppointmentId.New(), doctorId, patientId, dateTimeRange);

    public void ChangeStatus(AppointmentStatus status)
        => Status = status;

    public bool ChangePrescription(Prescription prescription)
    {
        if (Prescription == prescription) return false;
        Prescription = prescription;
        return true;
    }
}