using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Errors;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.AvailabilityExceptions.Commands;

public sealed record class CreateAvailabilityExceptionCommand(
    DoctorId DoctorId,
    Weekday DayOfWeek,
    DateRange DateRange,
    TimeRange TimeRange
);

public sealed class CreateAvailabilityExceptionHandler(
    IAvailabilityExceptionRepository exceptions,
    IDoctorRepository doctors,
    IUnitOfWork uow
)
{
    private readonly IAvailabilityExceptionRepository _exceptions = exceptions;
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Guid>> HandleAsync(
        CreateAvailabilityExceptionCommand cmd,
        CancellationToken ct
    )
    {
        if (!await _doctors.ExistsByIdAsync(cmd.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;
        
        var exception = AvailabilityException.Create(
            cmd.DoctorId,
            cmd.DayOfWeek,
            cmd.DateRange,
            cmd.TimeRange
        );

        if (await _exceptions.HasOverlapAsync(exception, ct))
            return AvailabilityErrors.AvailabilityException.Overlaps;

        await _exceptions.AddAsync(exception, ct);
        await _uow.SaveChangesAsync(ct);

        return exception.Id.Value;
    }
}