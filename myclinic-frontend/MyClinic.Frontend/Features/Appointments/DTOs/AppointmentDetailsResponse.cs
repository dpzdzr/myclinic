using MyClinic.Frontend.Features.Doctors.DTOs;
using MyClinic.Frontend.Features.Patients.DTOs;

namespace MyClinic.Frontend.Features.Appointments.DTOs;

public sealed record AppointmentDetailsResponse(
    Guid Id,
    DoctorResponse Doctor,
    PatientResponse Patient,
    DateTime Start,
    DateTime End,
    string? Prescription,
    string Status
);