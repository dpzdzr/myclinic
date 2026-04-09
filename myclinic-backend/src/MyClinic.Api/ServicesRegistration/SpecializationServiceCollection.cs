using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Features.Specializations.Commands;
using MyClinic.Handlers.Features.Specializations.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

public static class SpecializationServiceCollection
{
    public static IServiceCollection AddSpecializationServices (this IServiceCollection services)
    {
        // handler
        services.AddScoped<GetSpecializationsHandler>();
        services.AddScoped<CreateSpecializationHandler>();

        // repositories
        services.AddScoped<ISpecializationRepository, SpecializationRepository>();
        services.AddScoped<IDoctorSpecializationRepository, DoctorSpecializationRepository>();

        return services;
    }
}