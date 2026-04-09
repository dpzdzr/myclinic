using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.Patients.Queries;

namespace MyClinic.Api.Endpoints.Patients;

public static class GetPatientByIdEndpoint
{
    public static RouteGroupBuilder MapGetPatientById(this RouteGroupBuilder group)
    {
        group.MapGet("/{patientId:guid}", async (
            Guid patientId,
            GetPatientByIdHandler handler,
            CancellationToken ct,
            HttpContext ctx) =>
        {
            var query = new GetPatientByIdQuery(patientId);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}