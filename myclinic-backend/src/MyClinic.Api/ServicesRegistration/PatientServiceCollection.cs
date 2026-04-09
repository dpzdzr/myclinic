using MyClinic.Domain.Features.Patients.Repositories;
using MyClinic.Handlers.Features.Patients.Commands;
using MyClinic.Handlers.Features.Patients.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

public static class PatientServiceCollection
{
    public static IServiceCollection AddPatientServices(this IServiceCollection services)
    {
        // repository
        services.AddScoped<IPatientRepository, PatientRepository>();

        // handlers
        services.AddScoped<GetPatientsHandler>();
        services.AddScoped<GetPatientByIdHandler>();
        services.AddScoped<CreatePatientHandler>();
        services.AddScoped<ChangePatientFullNameHandler>();
        services.AddScoped<ChangePatientAddressHandler>();

        return services;
    }
}