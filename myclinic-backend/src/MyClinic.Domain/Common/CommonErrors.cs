using ErrorOr;

namespace MyClinic.Domain.Common;

public static class CommonErrors
{
    public static class EntityId
    {
        public static readonly Error GuidRequired = Error.Validation(
            code: "EntityId.Guid.Required",
            description: "Id cannot be empty.");
    }

    public static class FullName
    {
        public static readonly Error FirstNameRequired = Error.Validation(
            code: "FullName.First.Required",
            description: "First name is required.");

        public static readonly Error LastNameRequired = Error.Validation(
            code: "FullName.Last.Required",
            description: "Last name is required.");
    }
}
