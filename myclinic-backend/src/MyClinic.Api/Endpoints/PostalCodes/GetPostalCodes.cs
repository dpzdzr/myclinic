using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.PostalCodes.Queries;

namespace MyClinic.Api.Endpoints.PostalCodes;

public static class GetPostalCodesEndpoint
{
    public static RouteGroupBuilder MapGetPostalCodes(this RouteGroupBuilder group)
    {
        group.MapGet("/", async (
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            bool? desc,
            GetPostalCodesHandler handler,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            var query = new GetPostalCodesQuery(page, pageSize, search, sortBy, desc);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}