using MyClinic.Frontend.Features.Availability.DTOs;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;

namespace MyClinic.Frontend.Features.Availability.Services;

public interface IAvailabilityRuleApiClient
{
    Task<PagedResponse<AvailabilityRuleDto>> GetRulesAsync(
        Guid doctorId,
        int page,
        int pageSize,
        DateOnly? fromDate,
        DateOnly? toDate,
        DayOfWeek? day,
        bool? desc,
        CancellationToken ct = default
    );

    Task<Guid> CreateRuleAsync(
        Guid doctorId,
        AvailabilityRuleCreateDto dto,
        CancellationToken ct = default
    );
}