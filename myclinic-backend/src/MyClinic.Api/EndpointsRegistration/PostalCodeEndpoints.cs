using MyClinic.Api.Endpoints.Patients;
using MyClinic.Api.Endpoints.PostalCodes;
using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.PostalCodes.Commands;
using MyClinic.Handlers.Features.PostalCodes.Queries;

namespace MyClinic.Api.EndpointsRegistration;

public static class PostalCodesEndpoints
{
    public static IEndpointRouteBuilder MapPostalCodesEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGroup("/postalcodes")
            .WithTags("Postal codes")
            .MapGetPostalCodes()
            .MapGetPostalCodeById()
            .MapCreatePostalCodeEndpoint();

        return endpoints;
    }
}