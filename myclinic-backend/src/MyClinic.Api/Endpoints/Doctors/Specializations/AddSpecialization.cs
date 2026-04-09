using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Handlers.Features.Doctors.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.Specializations;

public sealed record class AddSpecializationRequest(
    Guid SpecializationId
);

public static class AddSpecializationEndpoint
{
    public static RouteGroupBuilder MapAddSpecialization(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            Guid doctorId,
            AddSpecializationRequest req,
            AddSpecializationHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var specIdResult = SpecializationId.FromGuid(req.SpecializationId);

            var errorList = ErrorOrHelpers.CombineErrors(doctorIdResult, specIdResult);
            if (errorList.Count > 0)
                return errorList.ToProblemHttpResult(ctx);

            var cmd = new AddSpecializationCommand(doctorIdResult.Value, specIdResult.Value);

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}