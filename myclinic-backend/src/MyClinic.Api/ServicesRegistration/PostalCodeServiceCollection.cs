using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Features.PostalCodes.Commands;
using MyClinic.Handlers.Features.PostalCodes.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

public static class PostalCodeServiceCollection
{
    public static IServiceCollection AddPostalCodeServices(this IServiceCollection services)
    {
        // repositories
        services.AddScoped<IPostalCodeRepository, PostalCodeRespository>();

        // handlers
        services.AddScoped<GetPostalCodeByIdHandler>();
        services.AddScoped<GetPostalCodesHandler>();
        services.AddScoped<CreatePostalCodeHandler>();

        return services;
    }
}