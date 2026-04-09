namespace MyClinic.Frontend.Features.Patients.DTOs;

public record PatientAddressRequest(
    string Street,
    string HouseNumber,
    string? ApartmentNumber,
    Guid PostalCodeId
);