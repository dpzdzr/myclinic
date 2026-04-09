using MyClinic.Frontend.Features.Appointments.DTOs;
using MyClinic.Frontend.Features.Common.Pagination;

namespace MyClinic.Frontend.Features.Appointments.Services;

internal interface IAppointmentApiClient
{
    Task<PagedResponse<AppointmentDetailsResponse>> GetAppointmentsDetailsAsync(
        int page, int pageSize,
        Guid? doctorId, Guid? patientId,
        DateOnly? from, DateOnly? to,
        bool? desc,
        CancellationToken ct = default
    );
    Task UpdateAppointmentPrescription(
        Guid appointmentId, 
        ChangeAppointmentPrescriptionRequest request, 
        CancellationToken ct = default
    );
    Task UpdateAppointmentStatus(
        Guid appointmentId, 
        ChangeAppointmentStatusRequest request, 
        CancellationToken ct = default
    );

    Task<Guid> CreateAppointmentAsync(
       CreateAppointmentRequest  request,
       CancellationToken ct = default
    );
}