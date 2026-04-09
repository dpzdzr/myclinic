using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Handlers.Features.AvailabilityRules.Commands;
using MyClinic.Handlers.Features.AvailabilityRules.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

internal static class AvailabilityRuleServiceCollection
{
    internal static IServiceCollection AddAvailabilityRuleServices(this IServiceCollection services)
    {
        services.AddScoped<IAvailabilityRuleRepository, AvailabilityRuleRepository>();

        services.AddScoped<CreateAvailabilityRuleHandler>();
        services.AddScoped<DeleteAvailabilityRuleHandler>();
        services.AddScoped<GetAvailabilityRulesHandler>();
        services.AddScoped<GetAvailabilityRuleHandler>();

        return services; 
    }
}