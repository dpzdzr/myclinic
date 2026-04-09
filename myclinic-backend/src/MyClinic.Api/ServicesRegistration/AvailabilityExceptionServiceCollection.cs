using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Handlers.Features.AvailabilityExceptions.Commands;
using MyClinic.Handlers.Features.AvailabilityExceptions.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

public static class AvailabilityExceptionServiceCollection
{
    public static IServiceCollection AddAvailabilityExceptionServices(this IServiceCollection services)
    {
        services.AddScoped<IAvailabilityExceptionRepository, AvailabilityExceptionRepository>();

        services.AddScoped<CreateAvailabilityExceptionHandler>();
        services.AddScoped<DeleteAvailabilityExceptionHandler>();
        services.AddScoped<GetAvailabilityExceptionsHandler>();

        return services;
    }
}