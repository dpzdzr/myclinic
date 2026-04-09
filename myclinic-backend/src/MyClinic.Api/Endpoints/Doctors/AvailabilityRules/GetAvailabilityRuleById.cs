using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityRules.Queries;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityRules;

internal static class GetAvailabilityRuleById
{
    internal static RouteGroupBuilder MapGetAvailabilityRuleById (this RouteGroupBuilder group)
    {
        group.MapGet("/{ruleId}", async (
            Guid doctorId,
            Guid ruleId,
            GetAvailabilityRuleHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var ruleIdResult = AvailabilityRuleId.FromGuid(ruleId);

            var errors = ErrorOrHelpers.CombineErrors(doctorIdResult, ruleIdResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var query = new GetAvailabilityRuleQuery(doctorIdResult.Value, ruleIdResult.Value);

            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}