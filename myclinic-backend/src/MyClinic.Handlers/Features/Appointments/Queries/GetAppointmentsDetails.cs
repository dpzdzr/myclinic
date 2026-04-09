using ErrorOr;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.PostalCodes.Errors;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.Appointments.Extensions;
using MyClinic.Handlers.Features.Appointments.Responses;
using MyClinic.Handlers.Features.Doctors.Extensions;
using MyClinic.Handlers.Features.Doctors.Responses;
using MyClinic.Handlers.Features.Patients.Extensions;
using MyClinic.Handlers.Features.Patients.Responses;
using MyClinic.Handlers.Features.PostalCodes.Extensions;
using MyClinic.Handlers.Features.Specializations.Responses;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.Appointments.Queries;

public sealed record GetAppointmentsDetailsQuery(
    DoctorId? DoctorId,
    PatientId? PatientId,
    int Page,
    int PageSize,
    DateOnly? FromDate,
    DateOnly? ToDate,
    bool? Desc
);

public sealed class GetAppointmentsDetailsHandler(
    IAppointmentRepository apptsRepo,
    IDoctorRepository doctorsRepo,
    IPatientRepository patientsRepo,
    ISpecializationRepository specializationsRepo,
    IPostalCodeRepository postalCodesRepo,
    IDoctorSpecializationRepository doctorSpecRepo
)
{
    private readonly IAppointmentRepository _appts = apptsRepo;
    private readonly IDoctorRepository _doctors = doctorsRepo;
    private readonly IPatientRepository _patients = patientsRepo;
    private readonly ISpecializationRepository _specializations = specializationsRepo;
    private readonly IPostalCodeRepository _postalCodes = postalCodesRepo;
    private readonly IDoctorSpecializationRepository _doctorSpec = doctorSpecRepo;

    public async Task<ErrorOr<PagedResult<AppointmentDetailsResponse>>> HandleAsync(
        GetAppointmentsDetailsQuery query,
        CancellationToken ct
    )
    {
        var validation = ValidatePagination.Validate(query.Page, query.PageSize);
        if (validation.IsError)
            return validation.Errors;

        Doctor? doctor = null;
        Patient? patient = null;

        if (query.DoctorId is not null)
        {
            doctor = await _doctors.GetDoctorById(query.DoctorId, ct);
            if (doctor is null)
                return DoctorErrors.Doctor.NotFoundById;
        }
        if (query.PatientId is not null)
        {
            patient = await _patients.GetByIdAsync(query.PatientId, ct);
            if (patient is null)
                return PatientErrors.Patient.NotFoundById;
        }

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

        var patientsIds = appts.Select(a => a.PatientId).Distinct().ToList();
        var patientsDictOrError = await GetPatientsResponsesDict(patientsIds, ct);
        if (patientsDictOrError.IsError)
            return patientsDictOrError.Errors;
        var patientsResponseDict = patientsDictOrError.Value;

        var doctorsIds = appts.Select(a => a.DoctorId).Distinct().ToList();
        var doctorsDictOrError = await GetDoctorsResponsesDict(doctorsIds, ct);
        if (doctorsDictOrError.IsError)
            return doctorsDictOrError.Errors;
        var doctorsResponseDict = doctorsDictOrError.Value;

        var responseList = new List<AppointmentDetailsResponse>();
        foreach (var appt in appts)
        {
            if (!patientsResponseDict.TryGetValue(appt.PatientId, out var patientResponse))
                return PatientErrors.Patient.NotFoundById;

            if (!doctorsResponseDict.TryGetValue(appt.DoctorId, out var doctorResponse))
                return DoctorErrors.Doctor.NotFoundById;

            var apptResponse = appt.ToDetailsResponse(doctorResponse, patientResponse);

            responseList.Add(apptResponse);
        }

        return new PagedResult<AppointmentDetailsResponse>(responseList,
            query.Page, query.PageSize, totalCount);
    }

    private async Task<ErrorOr<Dictionary<PatientId, PatientResponse>>> GetPatientsResponsesDict(
        IReadOnlyCollection<PatientId> patientIds,
        CancellationToken ct
    )
    {
        if (patientIds.Count == 0)
            return new Dictionary<PatientId, PatientResponse>();

        var patients = await _patients.GetByIdsAsync(patientIds, ct);

        var postalsIds = patients.Select(p => p.Address.PostalCodeId).Distinct().ToList();
        var postals = await _postalCodes.GetByIdsAsync(postalsIds, ct);
        var postalDict = postals.ToDictionary(pc => pc.Id);

        var result = new Dictionary<PatientId, PatientResponse>();

        foreach (var patient in patients)
        {
            if (!postalDict.TryGetValue(patient.Address.PostalCodeId, out var postal))
                return PostalCodeErrors.PostalCode.NotFound;

            result[patient.Id] = patient.ToResponse(postal.ToResponse());
        }

        return result;
    }

    private async Task<ErrorOr<Dictionary<DoctorId, DoctorResponse>>> GetDoctorsResponsesDict(
        IReadOnlyCollection<DoctorId> doctorIds,
        CancellationToken ct
    )
    {
        if (doctorIds.Count == 0)
            return new Dictionary<DoctorId, DoctorResponse>();

        var doctors = await _doctors.GetByIdsAsync(doctorIds, ct);

        var docSpecList = await _doctorSpec.GetByDoctorIds(doctorIds, ct);

        var doctorToSpecsIds = docSpecList
            .GroupBy(ds => ds.DoctorId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.SpecializationId).Distinct().ToList()
            );

        var specIdsList = doctorToSpecsIds.Values
            .SelectMany(x => x)
            .Distinct()
            .ToList();

        var specList = await _specializations.GetByIdsAsync(specIdsList, ct);

        var specByIdDict = specList.ToDictionary(s => s.Id);

        var result = doctors.ToDictionary(
            d => d.Id,
            d =>
            {
                var specResponses =
                    doctorToSpecsIds.TryGetValue(d.Id, out var specIds)
                    ? specIds
                        .Where(id => specByIdDict.ContainsKey(id))
                        .Select(id => SpecializationResponse.FromDomain(specByIdDict[id]))
                        .ToList()
                    : [];

                return d.ToResponse(specResponses);
            });

        return result;
    }
}