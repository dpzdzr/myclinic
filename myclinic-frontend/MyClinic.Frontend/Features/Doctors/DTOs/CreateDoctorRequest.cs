namespace MyClinic.Frontend.Features.Doctors.DTOs;

public record CreateDoctorRequest(
    string DoctorTitle,
    string FirstName,
    string? SecondName,
    string LastName,
    string LicenseNumber,
    Guid SpecializationId
);