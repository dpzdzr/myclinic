using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Errors;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.AvailabilityRules.Commands;

public sealed record class DeleteAvailabilityRuleCommand(
    DoctorId DoctorId,
    AvailabilityRuleId RuleId
);

public sealed class DeleteAvailabilityRuleHandler(
    IAvailabilityRuleRepository rules,
    IUnitOfWork uow
)
{
    private readonly IAvailabilityRuleRepository _rules = rules;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Deleted>> HandleAsync(
        DeleteAvailabilityRuleCommand cmd,
        CancellationToken ct
    )
    {
        var rule = await _rules.GetByIdAsync(cmd.RuleId, ct);
        if (rule is null)
            return AvailabilityErrors.AvailabilityRule.NotFound;

        if (rule.DoctorId != cmd.DoctorId)
            return AvailabilityErrors.DoctorId.NotFound;

        _rules.Delete(rule);

        await _uow.SaveChangesAsync(ct);

        return Result.Deleted;
    }
}
