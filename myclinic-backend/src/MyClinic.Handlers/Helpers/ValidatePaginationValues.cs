using ErrorOr;
using MyClinic.Handlers.Common;

namespace MyClinic.Handlers.Helpers;

public static class ValidatePagination
{
    public static ErrorOr<Success> Validate(int? page, int? pageSize)
    {
        if (page is null || pageSize is null || page < 1 || pageSize < 1)
            return CommonErrors.Pagination.Invalid;

        return new Success();
    }
}