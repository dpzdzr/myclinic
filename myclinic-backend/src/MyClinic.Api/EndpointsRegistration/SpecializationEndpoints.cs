using MyClinic.Api.Endpoints.Specializations;

namespace MyClinic.Api.EndpointsRegistration;

public static class SpecializationEndpoints
{
    public static IEndpointRouteBuilder MapSpecializationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGroup("/specializations")
            .WithTags("Specializations")
            .MapGetSpecializations()
            .MapCreateSpecialization();

        return endpoints;
    }
}