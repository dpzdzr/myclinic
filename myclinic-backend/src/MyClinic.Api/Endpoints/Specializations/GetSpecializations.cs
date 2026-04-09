using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.Specializations.Queries;

namespace MyClinic.Api.Endpoints.Specializations;

public static class GetSpecializationsEndpoint
{
    public static RouteGroupBuilder MapGetSpecializations(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            GetSpecializationsHandler handler,
            HttpContext ctx,
            CancellationToken ct,
            int page = 1,
            int pageSize = 10
        ) =>
        {
            var query = new GetSpecializationsQuery(page, pageSize);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}