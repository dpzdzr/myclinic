using MyClinic.Api.Endpoints.Doctors;
using MyClinic.Api.Endpoints.Doctors.AvailabilityExceptions;
using MyClinic.Api.Endpoints.Doctors.AvailabilityRules;
using MyClinic.Api.Endpoints.Doctors.Specializations;

namespace MyClinic.Api.EndpointsRegistration;

public static class DoctorsEndpoints
{
    public static IEndpointRouteBuilder MapDoctorEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var doctors = endpoints
            .MapGroup("/doctors")
            .WithTags("Doctors");

        doctors
            .MapGetDoctors()
            .MapCreateDoctor()
            .MapGetDoctorById()
            .MapGetFreeSlotsForDate();

        var specializations = doctors
            .MapGroup("/{doctorId:guid}/specializations");
        
        specializations
            .MapAddSpecialization()
            .MapRemoveSpecialization();

        var rules = doctors
            .MapGroup("/{doctorId:guid}/rules");

        rules
            .MapGetAvailabilityRules()
            .MapGetAvailabilityRuleById()
            .MapCreateAvailabilityRule()
            .MapDeleteAvailabilityRule();

        var exceptions = doctors
            .MapGroup("/{doctorId:guid}/exceptions");

        exceptions
            .MapCreateAvailabilityException()
            .MapDeleteAvailabilityExceptionEndpoint()
            .MapGetAvailabilityExceptions();

        return endpoints;
    }
}