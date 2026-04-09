using MyClinic.Api.Helpers;
using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Handlers.Features.Patients.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Patients;

public sealed record class ChangePatientFullNameRequest(
    string FirstName,
    string? SecondName,
    string LastName
);

public static class ChangeFullNameEndpoint
{
    public static RouteGroupBuilder MapChangePatientFullName(this RouteGroupBuilder group)
    {
        group.MapPut("/{patientId}/name", async (
            Guid patientId,
            ChangePatientFullNameRequest req,
            ChangePatientFullNameHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var patientIdResult = PatientId.FromGuid(patientId);
            var fullNameResult = FullName.Create(req.FirstName, req.LastName, req.SecondName);
            var errors = ErrorOrHelpers.CombineErrors(patientIdResult, fullNameResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var result = await handler.HandleAsync(
                new(patientIdResult.Value, fullNameResult.Value), ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}