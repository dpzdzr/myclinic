using MyClinic.Handlers.Features.Doctors.Responses;
using MyClinic.Handlers.Features.Patients.Responses;

namespace MyClinic.Handlers.Features.Appointments.Responses;

public sealed record class AppointmentDetailsResponse(
    Guid Id,
    DoctorResponse Doctor,
    PatientResponse Patient,
    DateTime Start,
    DateTime End,
    string? Prescription,
    string Status
);