using ErrorOr;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Features.Patients.Extensions;
using MyClinic.Handlers.Features.Patients.Responses;
using MyClinic.Handlers.Features.PostalCodes.Extensions;

namespace MyClinic.Handlers.Features.Patients.Queries;

public sealed record GetPatientByIdQuery(Guid Id);

public sealed class GetPatientByIdHandler(
    IPatientRepository patients,
    IPostalCodeRepository postals
)
{
    private readonly IPatientRepository _patients = patients;
    private readonly IPostalCodeRepository _postals = postals;

    public async Task<ErrorOr<PatientResponse>> HandleAsync(
        GetPatientByIdQuery query,
        CancellationToken ct
    )
    {
        var patientIdResult = PatientId.FromGuid(query.Id);
        if (patientIdResult.IsError)
            return patientIdResult.Errors;

        var patientId = patientIdResult.Value;

        var patient = await _patients.GetByIdAsync(patientId, ct);
        if (patient is null)
            return PatientErrors.Patient.NotFoundById;

        var postalCodeResponse = (await _postals.GetByIdAsync(patient.Address.PostalCodeId, ct))!.ToResponse();

        return patient.ToResponse(postalCodeResponse);
    }
}

