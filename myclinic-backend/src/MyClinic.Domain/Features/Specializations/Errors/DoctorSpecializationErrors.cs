using ErrorOr;

namespace MyClinic.Domain.Features.Specializations.Errors;

public static class DoctorSpecializationErrors
{
    public static readonly Error RelationExists = Error.Validation(
        code: "DoctorSpecialization.Exists",
        description: "Relation for given doctor and specialization already exists."
    );

    public static readonly Error NotFound = Error.NotFound(
        code: "DoctorSpecialization.NotFound",
        description: "DoctorSpecialization with given IDs not found."
    );
}