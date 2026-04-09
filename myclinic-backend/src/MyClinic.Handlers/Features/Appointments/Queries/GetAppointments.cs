using ErrorOr;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.Appointments.Extensions;
using MyClinic.Handlers.Features.Appointments.Responses;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.Appointments.Queries;

public sealed record class GetAppointmentsQuery(
    DoctorId? DoctorId,
    PatientId? PatientId,
    int Page,
    int PageSize,
    DateOnly? FromDate,
    DateOnly? ToDate,
    bool? Desc
);

public sealed class GetAppointmentsHandler(
    IAppointmentRepository appts,
    IDoctorRepository doctors,
    IPatientRepository patients
)
{
    private readonly IAppointmentRepository _appts = appts;
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IPatientRepository _patients = patients;

    public async Task<ErrorOr<PagedResult<AppointmentResponse>>> HandleAsync(
        GetAppointmentsQuery query,
        CancellationToken ct
    )
    {
        var validation = ValidatePagination.Validate(query.Page, query.PageSize);
        if (validation.IsError)
            return validation.Errors;

        if (query.DoctorId is not null)
            if (!await _doctors.ExistsByIdAsync(query.DoctorId, ct))
                return DoctorErrors.Doctor.NotFoundById;

        if (query.PatientId is not null)
            if (!await _patients.ExistsByIdAsync(query.PatientId, ct))
                return PatientErrors.Patient.NotFoundById;

        var (appts, totalCount) = await _appts.GetPagedAsync(
            query.Page,
            query.PageSize,
            query.DoctorId,
            query.PatientId,
            query.FromDate,
            query.ToDate,
            query.Desc,
            ct
        );

        var apptResponses = appts.Select(a => a.ToResponse()).ToList();

        return new PagedResult<AppointmentResponse>(
            apptResponses,
            query.Page,
            query.PageSize,
            totalCount
        );
    }
}