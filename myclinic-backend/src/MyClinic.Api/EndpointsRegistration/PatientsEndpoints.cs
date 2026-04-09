using MyClinic.Api.Endpoints.Patients;
using MyClinic.Api.Helpers;
using MyClinic.Handlers.Features.Patients.Commands;
using MyClinic.Handlers.Features.Patients.Queries;

namespace MyClinic.Api.EndpointsRegistration;

public static class PatientsEndpoints
{
    public static IEndpointRouteBuilder MapPatientsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapGroup("/patients")
            .WithTags("Patients")
            .MapGetPatients()
            .MapGetPatientById()
            .MapCreatePatient()
            //.MapUpdatePatient()
            .MapChangePatientFullName()
            .MapChangePatientAddress();

        return endpoints;
    }
}