using ErrorOr;

namespace MyClinic.Domain.Features.Specializations.Errors;

public static class SpecializationErrors
{
    public static class Specialization
    {
        public static readonly Error NotFoundById = Error.NotFound(
            code: "Specialization.NotFound",
            description: "Specialization with given Id not found."
        );
    }

    public static class SpecializationName
    {
        public static readonly Error NameRequired = Error.Validation(
            code: "SpecializationName.Name.Required",
            description: "Specialization name is required."
        );
    }
}