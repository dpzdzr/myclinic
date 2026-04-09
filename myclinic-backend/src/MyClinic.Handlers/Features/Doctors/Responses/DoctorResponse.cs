using MyClinic.Handlers.Features.Specializations.Responses;

namespace MyClinic.Handlers.Features.Doctors.Responses;

public sealed record DoctorResponse(
    Guid Id,
    string Title,
    string FirstName,
    string? SecondName,
    string LastName,
    string LicenseNumber,
    IReadOnlyList<SpecializationResponse> Specialization
);