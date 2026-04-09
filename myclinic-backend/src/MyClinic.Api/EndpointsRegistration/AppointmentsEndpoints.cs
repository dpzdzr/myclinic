using MyClinic.Api.Endpoints.Appointments;

namespace MyClinic.Api.EndpointsRegistration;

internal static class AppointmentsEndpoints
{
    public static IEndpointRouteBuilder MapAppointmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/appointments")
            .WithTags("Appointments")
            .MapCreateAppointment()
            .MapGetAppointmentById()
            .MapChangeAppointmentStatus()
            .MapGetAppointments()
            .MapGetAppointmentsDetails()
            .MapChangeAppointmentPrescription();
        
        return endpoints;
    }
}