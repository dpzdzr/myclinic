using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.AvailabilityRules.Extensions;
using MyClinic.Handlers.Features.AvailabilityRules.Responses;

namespace MyClinic.Handlers.Features.AvailabilityRules.Queries;

public sealed record GetAvailabilityRulesQuery(
    DoctorId DoctorId,
    int Page,
    int PageSize,
    DateOnly? FromDate,
    DateOnly? ToDate,
    DayOfWeek? Day,
    bool? Desc
);

public sealed class GetAvailabilityRulesHandler(
    IDoctorRepository doctors,
    IAvailabilityRuleRepository rules
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IAvailabilityRuleRepository _rules = rules;

    public async Task<ErrorOr<PagedResult<AvailabilityRuleResponse>>> HandleAsync(
        GetAvailabilityRulesQuery query,
        CancellationToken ct
    )
    {
        if (!await _doctors.ExistsByIdAsync(query.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        var (rules, totalCount) = await _rules.GetPagedByDoctorIdAsync(
            query.Page,
            query.PageSize,
            query.DoctorId,
            query.FromDate,
            query.ToDate,
            query.Day,
            query.Desc,
            ct
        );

        var responseList = rules
            .Select(r => r.ToResponse()) 
            .ToList();

        return new PagedResult<AvailabilityRuleResponse>(responseList, query.Page, query.PageSize, totalCount);
    }
}