using ErrorOr;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.PostalCodes.Extensions;
using MyClinic.Handlers.Features.PostalCodes.Responses;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.PostalCodes.Queries;

public record GetPostalCodesQuery(int Page, int PageSize, string? Search, string? SortBy, bool? Desc);

public class GetPostalCodesHandler(IPostalCodeRepository repo)
{
    private readonly IPostalCodeRepository _repo = repo;

    public async Task<ErrorOr<PagedResult<PostalCodeResponse>>> HandleAsync(GetPostalCodesQuery query, CancellationToken ct)
    {
        var validation = ValidatePagination.Validate(query.Page, query.PageSize);
        if (validation.IsError)
            return CommonErrors.Pagination.Invalid;

        var (postalCodes, totalCount) = await _repo.GetPagedAsync(query.Page, query.PageSize, query.Search, query.SortBy, query.Desc, ct);

        var responseList = postalCodes.Select(p => p.ToResponse()).ToList();

        return new PagedResult<PostalCodeResponse>(responseList, query.Page, query.PageSize, totalCount);
    }
}