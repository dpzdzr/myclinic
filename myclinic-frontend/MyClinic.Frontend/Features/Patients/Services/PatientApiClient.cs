using System.Net.Http.Json;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.Patients.DTOs;

namespace MyClinic.Frontend.Features.Patients.Services;

public class PatientApiClient(HttpClient httpClient) : IPatientApiClient
{
    public async Task<PagedResponse<PatientResponse>> GetPatientsAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var requestString = $"api/patients?page={page}&pageSize={pageSize}";

        if (!string.IsNullOrEmpty(search))
            requestString += $"&search={search}";

        var result =
            await httpClient.GetFromJsonAsync<PagedResponse<PatientResponse>>(requestString, cancellationToken);

        return result ?? new PagedResponse<PatientResponse>
        (
            Items: [],
            PageSize: pageSize,
            Page: page,
            TotalCount: 0
        );
    }

    public async Task<PatientResponse?> GetPatientByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<PatientResponse>(
            $"api/patients/{id}",
            cancellationToken
        );
    }

    public async Task UpdatePatientNameAsync(Guid id, PatientNameRequest request, CancellationToken ct = default)
    {
        var response = await httpClient.PutAsJsonAsync($"/api/patients/{id}/name", request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdatePatientAddressAsync(Guid id, PatientAddressRequest request, CancellationToken ct = default)
    {
        var response = await httpClient.PutAsJsonAsync($"/api/patients/{id}/address", request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<Guid> CreatePatientAsync(CreatePatientRequest req, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/api/patients", req, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Guid>(ct);
    }
}