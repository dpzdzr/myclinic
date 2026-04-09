using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Errors;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.AvailabilityExceptions.Commands;

public sealed record class DeleteAvailabilityExceptionCommand(
    DoctorId DoctorId,
    AvailabilityExceptionId ExceptionId
);

public sealed class DeleteAvailabilityExceptionHandler(
    IDoctorRepository doctors,
    IAvailabilityExceptionRepository exceptions,
    IUnitOfWork uow
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IAvailabilityExceptionRepository _exceptions = exceptions;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Deleted>> HandleAsync(
        DeleteAvailabilityExceptionCommand cmd,
        CancellationToken ct
    )
    {
        if (!await _doctors.ExistsByIdAsync(cmd.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        var exception = await _exceptions.GetById(cmd.ExceptionId, ct);

        if (exception is null)
            return AvailabilityErrors.AvailabilityException.NotFound;

        _exceptions.Delete(exception);
        await _uow.SaveChangesAsync(ct);

        return Result.Deleted;
    }
}