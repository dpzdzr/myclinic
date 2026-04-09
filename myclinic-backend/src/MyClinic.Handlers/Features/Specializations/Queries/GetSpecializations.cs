using ErrorOr;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.Specializations.Extensions;
using MyClinic.Handlers.Features.Specializations.Responses;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.Specializations.Queries;

public record GetSpecializationsQuery(
    int Page,
    int PageSize
);

public sealed class GetSpecializationsHandler(
    ISpecializationRepository specs
)
{
    private readonly ISpecializationRepository _specs = specs;

    public async Task<ErrorOr<PagedResult<SpecializationResponse>>> HandleAsync(
        GetSpecializationsQuery query,
        CancellationToken ct = default)
    {
        var validation = ValidatePagination.Validate(query.Page, query.PageSize);
        if (validation.IsError)
            return validation.Errors;

        var (specializations, totalCount) = await _specs.GetPagedAsync(
            query.Page,
            query.PageSize,
            ct
        );

        var responseList = specializations.Select(s => s.ToResponse()).ToList();

        return new PagedResult<SpecializationResponse>(
            responseList,
            query.Page,
            query.PageSize,
            totalCount
        );
    }
}