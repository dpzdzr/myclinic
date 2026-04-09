using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Handlers.Features.Doctors.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.Specializations;

public static class RemoveSpecializationEndpoint
{
    public static RouteGroupBuilder MapRemoveSpecialization(this RouteGroupBuilder group)
    {
        group.MapDelete("/{specializationId:guid}", async (
            Guid doctorId,
            Guid specializationId,
            RemoveSpecializationHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var specIdResult = SpecializationId.FromGuid(specializationId);

            var errorList = ErrorOrHelpers.CombineErrors(doctorIdResult, specIdResult);
            if (errorList.Count > 0)
                return errorList.ToProblemHttpResult(ctx);

            var cmd = new RemoveSpecializationCommand(doctorIdResult.Value, specIdResult.Value);

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}