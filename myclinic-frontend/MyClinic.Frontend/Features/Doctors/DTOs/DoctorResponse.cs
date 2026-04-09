using MyClinic.Frontend.Features.Specializations.DTOs;

namespace MyClinic.Frontend.Features.Doctors.DTOs;

public record DoctorResponse(
    Guid Id,
    string Title,
    string FirstName,
    string? SecondName,
    string LastName,
    string LicenseNumber,
    IReadOnlyList<SpecializationResponse> Specialization
);