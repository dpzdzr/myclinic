using ErrorOr;

namespace MyClinic.Domain.Features.PostalCodes.Errors;

public static class PostalCodeErrors
{
    public static class PostalCode
    {
        public static readonly Error NotFound = Error.Validation(
            code: "PostalCode.NotFound.Id",
            description: "Postal code with given ID not found."
        );
    }

    public static class City
    {
        public static readonly Error Required = Error.Validation(
            code: "City.Value.Required",
            description: "City value is required.");
    }

    public static class Code
    {
        public static readonly Error Required = Error.Validation(
            code: "Code.Value.Required",
            description: "Code value is required.");

        public static readonly Error InvalidFormat = Error.Validation(
            code: "Code.Value.InvalidFormat",
            description: "Code must be in format XX-XXX.");
    }
}