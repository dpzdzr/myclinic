using System.Net.Http.Json;
using MyClinic.Frontend.Features.Appointments.DTOs;
using MyClinic.Frontend.Features.Common.Pagination;
using Microsoft.AspNetCore.WebUtilities;

namespace MyClinic.Frontend.Features.Appointments.Services;

internal class AppointmentApiClient(HttpClient httpClient) : IAppointmentApiClient
{
    public async Task<PagedResponse<AppointmentDetailsResponse>> GetAppointmentsDetailsAsync(
        int page, int pageSize,
        Guid? doctorId, Guid? patientId,
        DateOnly? from, DateOnly? to,
        bool? desc, 
        CancellationToken ct = default
    )
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = page.ToString(),
            ["pageSize"] = pageSize.ToString(),
            ["doctorId"] = doctorId?.ToString(),
            ["patientId"] = patientId?.ToString(),
            ["from"] = from?.ToString("yyyy-MM-dd"),
            ["to"] = to?.ToString("yyyy-MM-dd"),
            ["desc"] = desc?.ToString()
        };
        
        var url = QueryHelpers.AddQueryString("/api/appointments/details", query);

        var result = await httpClient.GetFromJsonAsync<PagedResponse<AppointmentDetailsResponse>>(url, ct);

        return result ?? new PagedResponse<AppointmentDetailsResponse>
        (
            Items: [],
            PageSize: pageSize,
            Page: page,
            TotalCount: 0
        );
    }

    public async Task UpdateAppointmentPrescription(
        Guid appointmentId, 
        ChangeAppointmentPrescriptionRequest req, 
        CancellationToken ct = default
    )
    {
        var response = await httpClient.PutAsJsonAsync($"/api/appointments/{appointmentId}/prescription", req, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAppointmentStatus(
        Guid appointmentId, 
        ChangeAppointmentStatusRequest req, 
        CancellationToken ct = default
    )
    {
        var response = await httpClient.PutAsJsonAsync($"/api/appointments/{appointmentId}/status", req, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<Guid> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken ct = default)
    {
        var response = await httpClient.PostAsJsonAsync($"/api/appointments", request, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Guid>(ct);
    }
}