using MyClinic.Frontend.Features.PostalCodes;
using MyClinic.Frontend.Features.PostalCodes.DTOs;

namespace MyClinic.Frontend.Features.Patients.DTOs;

public sealed record PatientResponse(
    Guid Id,
    string FirstName,
    string? SecondName,
    string LastName,
    string Pesel,
    string Street,
    string HouseNumber,
    string? ApartmentNumber,
    PostalCodeResponse PostalCode,
    DateOnly DateOfBirth
);