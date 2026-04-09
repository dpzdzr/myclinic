namespace MyClinic.Frontend.Features.Appointments.DTOs;

public record CreateAppointmentRequest(
    Guid DoctorId,
    Guid PatientId,
    DateTime Start,
    DateTime End
);