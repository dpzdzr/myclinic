using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Errors;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.AvailabilityRules.Commands;

public sealed record CreateAvailabilityRuleCommand(
    DoctorId DoctorId,
    SlotMinutes Slots,
    Weekday Day,
    DateRange DateRange,
    TimeRange TimeRange
);

public sealed class CreateAvailabilityRuleHandler(
    IAvailabilityRuleRepository availabilityRepo,
    IDoctorRepository doctorRepo,
    IUnitOfWork uow
)
{
    private readonly IAvailabilityRuleRepository _availabilityRepo = availabilityRepo;
    private readonly IDoctorRepository _doctorRepo = doctorRepo;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Guid>> HandleAsync(
        CreateAvailabilityRuleCommand cmd,
        CancellationToken ct
    )
    {
        if (!await _doctorRepo.ExistsByIdAsync(cmd.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        if (await _availabilityRepo.HasOverlapAsync(cmd.DoctorId, cmd.Day, cmd.DateRange, cmd.TimeRange, ct))
            return AvailabilityErrors.AvailabilityRule.Overlaps;

        var rule = AvailabilityRule.Create(cmd.DoctorId, cmd.Slots, cmd.Day, cmd.DateRange, cmd.TimeRange);

        await _availabilityRepo.AddAsync(rule, ct);
        await _uow.SaveChangesAsync(ct);

        return rule.Id.Value;
    }
}