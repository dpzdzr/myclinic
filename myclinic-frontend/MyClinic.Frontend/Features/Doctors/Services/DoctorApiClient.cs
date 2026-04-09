using System.Net.Http.Json;
using MyClinic.Frontend.Features.Appointments.DTOs;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.Doctors.DTOs;

namespace MyClinic.Frontend.Features.Doctors.Services;

public class DoctorApiClient(HttpClient httpClient) : IDoctorApiClient
{
    public async Task<PagedResponse<DoctorResponse>> GetDoctorsAsync(
        int page = 1,
        int pageSize = 10,
        string? search = null,
        CancellationToken cancellationToken = default
    )
    {
        var requestString = $"api/doctors?page={page}&pageSize={pageSize}";
        
        if(search is not null)
            requestString += $"&search={search}";
        
        var result = await httpClient.GetFromJsonAsync<PagedResponse<DoctorResponse>>(
            requestString, 
            cancellationToken
        );

        return result ?? new PagedResponse<DoctorResponse>(
            Items: [],
            Page: page,
            PageSize: pageSize,
            TotalCount: 0
        );
    }

    public async Task<DoctorResponse?> GetDoctorByIdAsync(Guid doctorId, CancellationToken ct = default)
    {
        return await httpClient.GetFromJsonAsync<DoctorResponse>($"api/doctors/{doctorId}", ct);
    }

    public async Task<Guid> CreateDoctorAsync(CreateDoctorRequest req, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/api/doctors", req, ct);
        response.EnsureSuccessStatusCode();
        
        return await response.Content.ReadFromJsonAsync<Guid>(ct);
    }

    public async Task AddSpecializationAsync(Guid doctorId, AddSpecializationRequest req, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/api/doctors/{doctorId}/specializations", req, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveSpecializationAsync(Guid doctorId, Guid specializationId, CancellationToken ct = default)
    {
        var response = await httpClient.DeleteAsync($"/api/doctors/{doctorId}/specializations/{specializationId}", ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<SlotResponse>> GetSlotsForDateAsync(Guid doctorId, DateOnly date, CancellationToken ct = default)
    {   
        var dateString = date.ToString("yyyy-MM-dd");
        var result = await httpClient.GetFromJsonAsync<IReadOnlyList<SlotResponse>>($"/api/doctors/{doctorId}/slots?date={dateString}", ct);

        return result ?? [];
    }
}