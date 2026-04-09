using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityRules.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityRules;

internal static class DeleteAvailabilityRuleEndpoint
{
    internal static RouteGroupBuilder MapDeleteAvailabilityRule(this RouteGroupBuilder group)
    {
        group.MapDelete("/{ruleId}", async (
            Guid doctorId,
            Guid ruleId,
            DeleteAvailabilityRuleHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var ruleIdResult = AvailabilityRuleId.FromGuid(ruleId);

            var errors = ErrorOrHelpers.CombineErrors(doctorIdResult, ruleIdResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new DeleteAvailabilityRuleCommand(
                doctorIdResult.Value,
                ruleIdResult.Value
            );

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}
