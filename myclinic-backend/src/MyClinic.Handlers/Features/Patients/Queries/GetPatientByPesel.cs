using ErrorOr;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.Patients.ValueObjects;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Features.Patients.Extensions;
using MyClinic.Handlers.Features.Patients.Responses;
using MyClinic.Handlers.Features.PostalCodes.Extensions;

namespace MyClinic.Handlers.Features.Patients.Queries;

public record GetPatientByPeselQuery(string Pesel);

public sealed class GetPatientByPeselHandler(
    IPatientRepository patients,
    IPostalCodeRepository postals
)
{
    private readonly IPatientRepository _patients = patients;
    private readonly IPostalCodeRepository _postals = postals;

    public async Task<ErrorOr<PatientResponse>> HandleAsync(GetPatientByPeselQuery query, CancellationToken ct)
    {
        var peselResult = Pesel.Create(query.Pesel);
        if (peselResult.IsError)
            return peselResult.Errors;

        var pesel = peselResult.Value;

        var patient = await _patients.GetByPeselAsync(pesel, ct);
        if (patient is null)
            return PatientErrors.Patient.NotFoundById;

        var postal = (await _postals.GetByIdAsync(patient.Address.PostalCodeId, ct))!.ToResponse();

        return patient.ToResponse(postal);
    }
}