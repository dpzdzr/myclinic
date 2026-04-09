using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Features.Doctors.Commands;
using MyClinic.Handlers.Features.Doctors.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

public static class DoctorServiceCollection
{
    public static IServiceCollection AddDoctorServices(this IServiceCollection services)
    {
        // repository
        services.AddScoped<IDoctorRepository, DoctorRepository>();

        // handlers
        services.AddScoped<GetDoctorsHandler>();
        services.AddScoped<GetDoctorByIdHandler>();
        services.AddScoped<CreateDoctorHandler>();
        services.AddScoped<AddSpecializationHandler>();
        services.AddScoped<RemoveSpecializationHandler>();
        services.AddScoped<GetFreeSlotsForDateHandler>();

        return services;
    }
}