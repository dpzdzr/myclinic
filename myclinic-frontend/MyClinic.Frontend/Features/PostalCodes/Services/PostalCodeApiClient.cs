using System.Net.Http.Json;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.PostalCodes.DTOs;

namespace MyClinic.Frontend.Features.PostalCodes.Services;

public sealed class PostalCodeApiClient(HttpClient httpClient) : IPostalCodeApiClient
{
    public async Task<PagedResponse<PostalCodeResponse>> GetAsync(int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var response = await httpClient.GetFromJsonAsync<PagedResponse<PostalCodeResponse>>($"/api/postalcodes?page={page}&pageSize={pageSize}", ct);

        return response ?? new PagedResponse<PostalCodeResponse>
        (
            Items: [],
            PageSize: pageSize,
            Page: page,
            TotalCount: 0
        );
    }

    public async Task<Guid> CreateAsync(CreatePostalCodeRequest request, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync("/api/postalcodes", request, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Guid>(ct);
    }
}