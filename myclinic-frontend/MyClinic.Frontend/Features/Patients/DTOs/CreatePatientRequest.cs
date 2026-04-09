namespace MyClinic.Frontend.Features.Patients.DTOs;

public record CreatePatientRequest(
    string FirstName,
    string? SecondName,
    string LastName,
    string Pesel,
    string Street,
    string HouseNumber,
    string? ApartmentNumber,
    Guid PostalCodeId
);