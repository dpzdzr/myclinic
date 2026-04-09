using ErrorOr;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.Doctors.Extensions;
using MyClinic.Handlers.Features.Doctors.Responses;
using MyClinic.Handlers.Features.Specializations.Responses;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.Doctors.Queries;

public sealed record GetDoctorsQuery(
    int Page, int PageSize, string? Search, string? SortBy, bool? Desc
);

public sealed class GetDoctorsHandler(
    IDoctorRepository doctors,
    ISpecializationRepository specializations,
    IDoctorSpecializationRepository docSpecs
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly ISpecializationRepository _specs = specializations;
    private readonly IDoctorSpecializationRepository _docSpecs = docSpecs;

    public async Task<ErrorOr<PagedResult<DoctorResponse>>> HandleAsync(
        GetDoctorsQuery query,
        CancellationToken ct
    )
    {
        var validation = ValidatePagination.Validate(query.Page, query.PageSize);
        if (validation.IsError)
            return validation.Errors;

        var (doctors, totalCount) = await _doctors.GetPagedAsync(
            query.Page, query.PageSize, query.Search, query.SortBy, query.Desc, ct
        );

        var doctorIds = doctors
            .Select(d => d.Id)
            .ToList();
        var docSpecList = await _docSpecs.GetByDoctorIds(doctorIds, ct);

        var doctorToSpecsIds = docSpecList
            .GroupBy(ds => ds.DoctorId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.SpecializationId).Distinct().ToList()
            );

        var specIdsList = doctorToSpecsIds.Values
            .SelectMany(x => x)
            .Distinct()
            .ToList();

        var specList = await _specs.GetByIdsAsync(specIdsList, ct);

        var specByIdDict = specList.ToDictionary(s => s.Id);

        var responseList = doctors
            .Select(d =>
            {
                var specResponses =
                    doctorToSpecsIds.TryGetValue(d.Id, out var specIds)
                    ? specIds
                        .Where(id => specByIdDict.ContainsKey(id))
                        .Select(id => SpecializationResponse.FromDomain(specByIdDict[id]))
                        .ToList()
                    : [];

                return d.ToResponse(specResponses); 
            })
            .ToList();

        return new PagedResult<DoctorResponse>(responseList, query.Page, query.PageSize, totalCount);
    }
}
