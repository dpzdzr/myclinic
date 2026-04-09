using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.Doctors.Queries;

namespace MyClinic.Api.Endpoints.Doctors;

public static class GetDoctorsEndpoint
{
    public static RouteGroupBuilder MapGetDoctors(this RouteGroupBuilder group)
    {
        group.MapGet("/", async(
            string? search,
            string? sortBy,
            bool? desc,
            GetDoctorsHandler handler,
            HttpContext ctx,
            CancellationToken ct,
            int page = 1,
            int pageSize = 10
        ) =>
        {
            var query = new GetDoctorsQuery(page, pageSize, search, sortBy, desc);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}