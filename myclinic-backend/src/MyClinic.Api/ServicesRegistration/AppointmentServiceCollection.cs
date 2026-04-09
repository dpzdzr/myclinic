using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Handlers.Features.Appointments.Commands;
using MyClinic.Handlers.Features.Appointments.Queries;
using MyClinic.Infrastructure.Persistence.Repositories;

namespace MyClinic.Api.ServicesRegistration;

internal static class AppointmentServiceCollection
{
    public static IServiceCollection AddAppointmentServices(this IServiceCollection services)
    {
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        services.AddScoped<CreateAppointmentHandler>();
        services.AddScoped<ChangeAppointmentStatusHandler>();
        services.AddScoped<GetAppointmentByIdHandler>();
        services.AddScoped<GetAppointmentsHandler>();
        services.AddScoped<GetAppointmentsDetailsHandler>();
        services.AddScoped<ChangeAppointmentPrescriptionHandler>();
        
        return services;
    }
}