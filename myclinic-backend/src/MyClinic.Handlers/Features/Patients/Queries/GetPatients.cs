using ErrorOr;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.PostalCodes.Errors;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.Patients.Extensions;
using MyClinic.Handlers.Features.Patients.Responses;
using MyClinic.Handlers.Features.PostalCodes.Extensions;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.Patients.Queries;

public record GetPatientsQuery(
    int Page, int PageSize, string? Search, string? SortBy, bool? Desc);

public sealed class GetPatientsHandler(
    IPatientRepository patients,
    IPostalCodeRepository postals
)
{
    private readonly IPatientRepository _patients = patients;
    private readonly IPostalCodeRepository _postals = postals;

    public async Task<ErrorOr<PagedResult<PatientResponse>>> HandleAsync(GetPatientsQuery query, CancellationToken ct)
    {
        var validation = ValidatePagination.Validate(query.Page, query.PageSize);
        if (validation.IsError)
            return validation.Errors;

        var (patients, totalCount) = await _patients.GetPagedAsync(
            page: query.Page,
            pageSize: query.PageSize,
            search: query.Search,
            sortBy: query.SortBy,
            desc: query.Desc,
            ct: ct);

        var postalIds = patients
            .Select(p => p.Address.PostalCodeId)
            .Distinct()
            .ToList();
        var postals = await _postals.GetByIdsAsync(postalIds, ct);
        var postalDict = postals.ToDictionary(p => p.Id);

        var responseList = new List<PatientResponse>();

        foreach (var patient in patients)
        {
            if (!postalDict.TryGetValue(patient.Address.PostalCodeId, out var postalDomain))
                return PostalCodeErrors.PostalCode.NotFound;

            var postalResponse = postalDomain.ToResponse();

            responseList.Add(patient.ToResponse(postalResponse));
        }

        return new PagedResult<PatientResponse>(responseList, query.Page, query.PageSize, totalCount);
    }
}