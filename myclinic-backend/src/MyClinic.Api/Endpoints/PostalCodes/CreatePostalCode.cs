using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.PostalCodes.Commands;

namespace MyClinic.Api.Endpoints.PostalCodes;

public static class CreatePostalCodeEndpoint
{
    public static RouteGroupBuilder MapCreatePostalCodeEndpoint(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            CreatePostalCodeCommand cmd,
            CreatePostalCodeHandler handler,
            HttpContext ctx,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(cmd, ct);

            return result.ToCreated(ctx, id => $"/api/postalcodes/{id}");
        });

        return group;
    }
}