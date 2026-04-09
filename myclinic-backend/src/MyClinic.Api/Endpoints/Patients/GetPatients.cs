using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.Patients.Queries;

namespace MyClinic.Api.Endpoints.Patients;

public static class GetPatientsEndpoint
{
    public static RouteGroupBuilder MapGetPatients(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            string? search,
            string? sortBy,
            bool? desc,
            GetPatientsHandler handler,
            CancellationToken ct,
            HttpContext ctx,
            int page = 1,
            int pageSize = 10
        ) =>
        {
            var query = new GetPatientsQuery(page, pageSize, search, sortBy, desc);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}