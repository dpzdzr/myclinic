using System.Net.Http.Json;
using MyClinic.Frontend.Features.Availability.DTOs;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;

namespace MyClinic.Frontend.Features.Availability.Services;

public class AvailabilityRuleApiClient(HttpClient httpClient) : IAvailabilityRuleApiClient
{
    public async Task<PagedResponse<AvailabilityRuleDto>> GetRulesAsync(
        Guid doctorId, 
        int page, 
        int pageSize, 
        DateOnly? fromDate, 
        DateOnly? toDate, 
        DayOfWeek? day,
        bool? desc,
        CancellationToken ct = default    
    )
    {
        var requestString = $"/api/doctors/{doctorId}/rules?page={page}&pageSize={pageSize}";

        if (fromDate is not null)
            requestString += $"&fromDate={fromDate}";
        if (toDate is not null)
            requestString += $"&toDate={toDate}";
        if (day is not null)
            requestString += $"&day={day}";
        if (desc is not null)
            requestString += $"&desc={desc}";

        var result = await httpClient.GetFromJsonAsync<PagedResponse<AvailabilityRuleDto>>(
            requestString,
            ct
        );

        return result ?? new PagedResponse<AvailabilityRuleDto>(
            Items: [],
            Page: page,
            PageSize: pageSize,
            TotalCount: 0
        );
    }

    public async Task<Guid> CreateRuleAsync(Guid doctorId, AvailabilityRuleCreateDto dto, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            $"/api/doctors/{doctorId}/rules", dto, ct);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Guid>(ct);

        return result;
    }
}