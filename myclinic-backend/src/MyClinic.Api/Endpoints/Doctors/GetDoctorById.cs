using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.Doctors.Queries;

namespace MyClinic.Api.Endpoints.Doctors;

public static class GetDoctorByIdEndpoint
{
    public static RouteGroupBuilder MapGetDoctorById(this RouteGroupBuilder group)
    {
        group.MapGet("/{doctorId:guid}", async (
            Guid doctorId,
            GetDoctorByIdHandler handler,
            CancellationToken ct,
            HttpContext ctx) =>
        {
            var doctorIdResult = DoctorId.FromGuid(doctorId);
            if (doctorIdResult.IsError)
                return doctorIdResult.Errors.ToProblemHttpResult(ctx);

            var query = new GetDoctorByIdQuery(doctorIdResult.Value);
            var result = await handler.HandleAsync(query, ct);

            return result.ToHttpResult(ctx);
        });

        return group;
    }

}