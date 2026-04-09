using ErrorOr;
using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Patients.Commands;

public sealed record class ChangePatientFullNameCommand(
    PatientId Id,
    FullName Name
);

public sealed class ChangePatientFullNameHandler(
    IPatientRepository patients,
    IUnitOfWork uow
)
{
    private readonly IPatientRepository _patients = patients;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Updated>> HandleAsync(
        ChangePatientFullNameCommand cmd,
        CancellationToken ct = default
    )
    {
        var patient = await _patients.GetByIdAsync(cmd.Id, ct);
        if (patient is null)
            return PatientErrors.Patient.NotFoundById;

        patient.ChangeFullName(cmd.Name);

        await _uow.SaveChangesAsync(ct);

        return Result.Updated;
    }
}