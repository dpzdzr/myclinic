using ErrorOr;
using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.Errors;
using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Domain.Features.Patients.ValueObjects;
using MyClinic.Domain.Features.PostalCodes.Errors;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Patients.Commands;

public record CreatePatientCommand(
    FullName Name,
    Pesel Pesel,
    Address Address
);

public sealed class CreatePatientHandler(IPatientRepository patientRepo, IPostalCodeRepository postalCodeRepo, IUnitOfWork uow)
{
    private readonly IPatientRepository _patientRepo = patientRepo;
    private readonly IPostalCodeRepository _postalCodeRepo = postalCodeRepo;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Guid>> HandleAsync(CreatePatientCommand command, CancellationToken ct)
    {
        bool postalCodeExists = await _postalCodeRepo.ExistsAsync(command.Address.PostalCodeId, ct);
        if (!postalCodeExists)
            return PostalCodeErrors.PostalCode.NotFound;

        if (await _patientRepo.ExistsByPeselAsync(command.Pesel, ct))
            return PatientErrors.Patient.PeselAlreadyExists;

        var patient = Patient.Create(command.Name, command.Pesel, command.Address);
        await _patientRepo.AddAsync(patient, ct);
        await _uow.SaveChangesAsync(ct);

        return patient.Id.Value;
    }
}