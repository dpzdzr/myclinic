namespace MyClinic.Frontend.Features.Common.Pagination;

public sealed record PagedResponse<T>(
    List<T> Items,
    int Page,
    int PageSize,
    int TotalCount
);