using ErrorOr;

namespace MyClinic.Domain.Features.Doctors.Errors;

public static class DoctorErrors
{
    public static class Doctor
    {
        public static readonly Error NotFoundById = Error.NotFound(
            code: "Doctor.NotFound",
            description: "Doctor with given ID not found."
        );
    }

    public static class LicenseNumber
    {
        public static readonly Error Required = Error.Validation(
            code: "LicenseNumber.Value.Required",
            description: "License number is required.");

        public static readonly Error InvalidFormat = Error.Validation(
            code: "LicenseNumber.Value.InvalidFormat",
            description: "License number must consist of 7 digits only and cannot start with 0.");

        public static readonly Error InvalidCheckDigit = Error.Validation(
            code: "LicenseNumber.Value.InvalidCheckDigit",
            description: "Invalid license number check digit.");
    }

    public static class DoctorTitle
    {
        public static readonly Error TitleRequired = Error.Validation(
            code: "DoctorTitle.Title.Required",
            description: "Doctor title is required."
        );
    }
}
