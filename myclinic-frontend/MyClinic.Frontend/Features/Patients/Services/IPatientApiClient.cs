using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.Patients.DTOs;

namespace MyClinic.Frontend.Features.Patients.Services;

public interface IPatientApiClient
{
    Task<PagedResponse<PatientResponse>> GetPatientsAsync(
        int page, int pageSize,
        string? search = null, 
        CancellationToken cancellationToken = default);
    Task<PatientResponse?> GetPatientByIdAsync(
        Guid id, 
        CancellationToken cancellationToken = default);
    Task UpdatePatientNameAsync(
        Guid id, 
        PatientNameRequest request, 
        CancellationToken cancellationToken = default);
    Task UpdatePatientAddressAsync(
        Guid id, 
        PatientAddressRequest  request, 
        CancellationToken cancellationToken = default);
    Task<Guid> CreatePatientAsync(
        CreatePatientRequest req,
        CancellationToken ct = default
    );
}