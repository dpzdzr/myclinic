using ErrorOr;
using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Doctors.ValueObjects;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Domain.Features.Specializations.Errors;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Abstractions;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.Doctors.Commands;

public sealed record CreateDoctorCommand(
    DoctorTitle Title,
    FullName Name,
    LicenseNumber Number,
    SpecializationId SpecId
);

public sealed class CreateDoctorHandler(
    IDoctorRepository doctors,
    ISpecializationRepository specs,
    IDoctorSpecializationRepository docSpecs,
    IUnitOfWork uow
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly ISpecializationRepository _specs = specs;
    private readonly IDoctorSpecializationRepository _docSpecs = docSpecs; 
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Guid>> HandleAsync(
        CreateDoctorCommand cmd,
        CancellationToken ct
    )
    {
        if (!await _specs.ExistsByIdAsync(cmd.SpecId, ct))
            return SpecializationErrors.Specialization.NotFoundById;

        var doctor = Doctor.Create(cmd.Name, cmd.Title, cmd.Number);
        await _doctors.AddAsync(doctor, ct);

        var relation = DoctorSpecialization.Create(doctor.Id, cmd.SpecId);
        await _docSpecs.AddAsync(relation, ct);

        await _uow.SaveChangesAsync(ct);

        return doctor.Id.Value;
    }
}