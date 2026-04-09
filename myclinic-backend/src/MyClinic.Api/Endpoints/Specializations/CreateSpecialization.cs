using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.Specializations.Commands;

namespace MyClinic.Api.Endpoints.Specializations;

public static class CreateSpecializationsEndpoint
{
    public static RouteGroupBuilder MapCreateSpecialization(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            CreateSpecializationCommand cmd,
            CreateSpecializationHandler handler,
            HttpContext ctx,
            CancellationToken ct
        ) =>
        {
            var result = await handler.HandleAsync(cmd, ct);
            return result.ToCreated(ctx, id => $"/api/specializations/{id}");
        });

        return group;
    }
}