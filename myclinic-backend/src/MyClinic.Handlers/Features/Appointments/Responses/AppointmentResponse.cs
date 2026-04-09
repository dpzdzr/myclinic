namespace MyClinic.Handlers.Features.Appointments.Responses;

public sealed record AppointmentResponse(
    Guid Id,
    Guid DoctorId,
    Guid PatientId,
    DateTime Start,
    DateTime End,
    string? Prescription,
    string Status
);