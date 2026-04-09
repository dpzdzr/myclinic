using MyClinic.Handlers.Features.PostalCodes.Responses;

namespace MyClinic.Handlers.Features.Patients.Responses;

public record PatientResponse
(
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