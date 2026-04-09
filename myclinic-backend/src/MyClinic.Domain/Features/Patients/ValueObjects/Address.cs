using ErrorOr;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.PostalCodes.Entity;

namespace MyClinic.Domain.Features.Patients.ValueObjects;

public sealed record class Address
{
    public string Street { get; } = null!;
    public string HouseNumber { get; } = null!;
    public string? ApartmentNumber { get; }
    public PostalCodeId PostalCodeId { get; } = null!;

    private Address() { }
    private Address(string street, string houseNumber, string? apartmentNumber, PostalCodeId postalCodeId)
        => (Street, HouseNumber, ApartmentNumber, PostalCodeId) = (street, houseNumber, apartmentNumber, postalCodeId);

    public static ErrorOr<Address> Create(string? street, string? houseNumber, string? apartmentNumber, PostalCodeId? postalCodeId)
    {
        var normalizedStreet = Normalize(street);
        var normalizedHouse = Normalize(houseNumber);
        var normalizedApt = Normalize(apartmentNumber);

        var errors = Validate(normalizedStreet, normalizedHouse, postalCodeId);

        if (errors.Count > 0)
            return errors;

        return new Address(normalizedStreet!, normalizedHouse!, normalizedApt, postalCodeId!);
    }

    private static List<Error> Validate(string? street, string? houseNumber, PostalCodeId? postalCodeId)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(street))
            errors.Add(PatientErrors.Address.StreetRequired);

        if (string.IsNullOrWhiteSpace(houseNumber))
            errors.Add(PatientErrors.Address.HouseNumberRequired);

        if (postalCodeId is null)
            errors.Add(PatientErrors.Address.PostalCodeIdRequired);

        return errors;
    }
    private static string? Normalize(string? s)
        => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}