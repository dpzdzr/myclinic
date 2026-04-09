using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.AvailabilityExceptions.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors.AvailabilityExceptions;

public static class DeleteAvailabilityExceptionEndpoint
{
    public static RouteGroupBuilder MapDeleteAvailabilityExceptionEndpoint(this RouteGroupBuilder group)
    {
        group.MapDelete("/{exceptionId:guid}", async (
            Guid doctorId,
            Guid exceptionId,
            DeleteAvailabilityExceptionHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            var exceptionIdResult = AvailabilityExceptionId.FromGuid(exceptionId);

            var errors = ErrorOrHelpers.CombineErrors(doctorIdResult, exceptionIdResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new DeleteAvailabilityExceptionCommand(doctorIdResult.Value, exceptionIdResult.Value);

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}