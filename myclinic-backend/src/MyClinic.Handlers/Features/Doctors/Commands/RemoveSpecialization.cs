using ErrorOr;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Domain.Features.Specializations.Errors;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Doctors.Commands;

public sealed record class RemoveSpecializationCommand(
    DoctorId DoctorId,
    SpecializationId SpecializationId 
);

public sealed class RemoveSpecializationHandler(
    IDoctorSpecializationRepository doctorSpecializations,
    IDoctorRepository doctors,
    ISpecializationRepository specializations,
    IUnitOfWork uow
)
{
    private readonly IDoctorSpecializationRepository _doctorSpecializations = doctorSpecializations;
    private readonly IDoctorRepository _doctors = doctors;
    private readonly ISpecializationRepository _specializations = specializations;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Deleted>> HandleAsync(
        RemoveSpecializationCommand cmd,
        CancellationToken ct    
    )
    {
        if (!await _doctors.ExistsByIdAsync(cmd.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        if (!await _specializations.ExistsByIdAsync(cmd.SpecializationId, ct))
            return SpecializationErrors.Specialization.NotFoundById;

        var ds = await _doctorSpecializations.GetById(cmd.DoctorId, cmd.SpecializationId, ct);

        if (ds is null)
            return DoctorSpecializationErrors.NotFound;

        _doctorSpecializations.Delete(ds);
        await _uow.SaveChangesAsync(ct);

        return Result.Deleted;
    }
}