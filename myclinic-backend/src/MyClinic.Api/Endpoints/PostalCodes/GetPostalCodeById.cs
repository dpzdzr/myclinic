using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.PostalCodes.Queries;

namespace MyClinic.Api.Endpoints.PostalCodes;

public static class GetPostalCodeByIdEndpoint
{
    public static RouteGroupBuilder MapGetPostalCodeById(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", async (
            Guid id,
            GetPostalCodeByIdHandler handler,
            CancellationToken ct,
            HttpContext ctx) =>
        {
            var query = new GetPostalCodeByIdQuery(id);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }
}