using ErrorOr;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.Patients.ValueObjects;
using MyClinic.Domain.Features.PostalCodes.Errors;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Patients.Commands;

public sealed record class ChangePatientAddressCommand(
    PatientId Id,
    Address Address
);

public sealed class ChangePatientAddressHandler(
    IPatientRepository patients,
    IPostalCodeRepository postals,
    IUnitOfWork uow
)
{
    private readonly IPatientRepository _patients = patients;
    private readonly IPostalCodeRepository _postals = postals;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Updated>> HandleAsync(
        ChangePatientAddressCommand cmd,
        CancellationToken ct = default
    )
    {
        if (!await _postals.ExistsAsync(cmd.Address.PostalCodeId, ct))
            return PostalCodeErrors.PostalCode.NotFound;

        var patient = await _patients.GetByIdAsync(cmd.Id, ct);
        if (patient is null)
            return PatientErrors.Patient.NotFoundById;

        patient.ChangeAddress(cmd.Address);
        await _uow.SaveChangesAsync(ct);

        return Result.Updated;
    }
}