using ErrorOr;

namespace MyClinic.Domain.Features.Patients.Errors;

public static class PatientErrors
{
    public static class Patient
    {
        public static readonly Error NotFoundById = Error.NotFound(
            code: "Patient.NotFound.Id",
            description: "Patient with given ID not found."
        );

        public readonly static Error NotFoundByPesel = Error.NotFound(
            code: "Patient.NotFound.Pesel",
            description: "Patient with given PESEL not found."
        );

        public readonly static Error PeselAlreadyExists = Error.Conflict(
            code: "Patient.PeselAlreadyExists",
            description: "Patient with this PESEL already exists."
        );
    }

    public static class Pesel
    {
        public static readonly Error Required = Error.Validation(
            code: "Pesel.Value.Required",
            description: "PESEL is required.");

        public static readonly Error InvalidFormat = Error.Validation(
            code: "Pesel.Value.InvalidFormat",
            description: "PESEL must consist of 10 digits only.");

        public static readonly Error InvalidCheckDigit = Error.Validation(
            code: "Pesel.Value.InvalidCheckDigit",
            description: "Invalid PESEL check digit.");
    }

    public static class BirthDate
    {
        public static readonly Error DateRequired = Error.Validation(
            code: "BirthDate.Value.Required",
            description: "Birth date value is required.");

        public static readonly Error InvalidFormat = Error.Validation(
            code: "BirthDate.Value.InvalidFormat",
            description: "Birth date value must be in dd-MM-yyyy format.");

        public static readonly Error DateInFuture = Error.Validation(
            code: "BirthDate.Value.DateInFuture",
            description: "Birth date can not be in the future.");

        public static readonly Error TooOldDate = Error.Validation(
            code: "BirthDate.Value.TooOldDate",
            description: "Birth date is too old.");
    }

    public static class Address
    {
        public static readonly Error StreetRequired = Error.Validation(
            code: "Address.Street.Required",
            description: "Street is required.");

        public static readonly Error HouseNumberRequired = Error.Validation(
            code: "Address.HouseNumber.Required",
            description: "House number is required.");

        public static readonly Error PostalCodeIdRequired = Error.Validation(
            code: "Address.PostalCodeId.Required",
            description: "Postal code Id is required.");
    }
}
