using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Errors;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Features.AvailabilityRules.Extensions;
using MyClinic.Handlers.Features.AvailabilityRules.Responses;

namespace MyClinic.Handlers.Features.AvailabilityRules.Queries;

public sealed record class GetAvailabilityRuleQuery(
    DoctorId DoctorId,
    AvailabilityRuleId RuleId
);


public sealed class GetAvailabilityRuleHandler(
    IAvailabilityRuleRepository rules,
    IDoctorRepository doctors
)
{
    private readonly IAvailabilityRuleRepository _rules = rules;
    private readonly IDoctorRepository _doctors = doctors;

    public async Task<ErrorOr<AvailabilityRuleResponse>> HandleAsync(
        GetAvailabilityRuleQuery query,
        CancellationToken ct
    )
    {
        if (!await _doctors.ExistsByIdAsync(query.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        return await _rules.GetByIdAsync(query.RuleId, ct) is AvailabilityRule rule
            ? rule.ToResponse()
            : AvailabilityErrors.AvailabilityRule.NotFound;
    }
}