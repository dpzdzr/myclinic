using System.Net.Http.Json;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.Specializations.DTOs;

namespace MyClinic.Frontend.Features.Specializations.Services;

public class SpecializationApiClient(HttpClient httpClient) : ISpecializationApiClient
{
    public async Task<PagedResponse<SpecializationResponse>> GetAsync(
        int page=1, int pageSize=10, CancellationToken ct = default)
    {
        var requestString = $"api/specializations?page={page}&pageSize={pageSize}";

        var result = await httpClient.GetFromJsonAsync<PagedResponse<SpecializationResponse>>(requestString, ct);

        return result ?? new PagedResponse<SpecializationResponse>(
            Items: [],
            PageSize: pageSize,
            Page: page,
            TotalCount: 0);
    }

    public async Task<Guid> CreateAsync(CreateSpecializationRequest request, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/api/specializations", request, ct);
        response.EnsureSuccessStatusCode();
        
        return  await response.Content.ReadFromJsonAsync<Guid>(ct);
    }
}