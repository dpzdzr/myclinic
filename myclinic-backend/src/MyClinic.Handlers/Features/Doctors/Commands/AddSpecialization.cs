using ErrorOr;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Domain.Features.Specializations.Errors;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Doctors.Commands;

public sealed record class AddSpecializationCommand(
    DoctorId DId,
    SpecializationId SId);

public class AddSpecializationHandler(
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

    
    public async Task<ErrorOr<Updated>> HandleAsync(AddSpecializationCommand cmd, CancellationToken ct)
    {
        if (!await _doctors.ExistsByIdAsync(cmd.DId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        if (!await _specs.ExistsByIdAsync(cmd.SId, ct))
            return SpecializationErrors.Specialization.NotFoundById;

        var docSpec = DoctorSpecialization.Create(cmd.DId, cmd.SId);

        if (await _docSpecs.ExistsAsync(docSpec, ct))
            return DoctorSpecializationErrors.RelationExists;

        await _docSpecs.AddAsync(docSpec, ct);
        await _uow.SaveChangesAsync(ct);

        return Result.Updated;
    }
}