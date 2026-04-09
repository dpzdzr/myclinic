using ErrorOr;

namespace MyClinic.Handlers.Common;

public static class CommonErrors
{
    public static class Pagination
    {
        public static readonly Error Invalid = Error.Validation(
            code: "Handlers.Common.Pagination",
            description: "Invalid page or page size.");
    }
}