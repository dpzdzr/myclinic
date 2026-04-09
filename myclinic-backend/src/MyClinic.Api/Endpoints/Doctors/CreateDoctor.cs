using MyClinic.Api.Helpers;
using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Doctors.ValueObjects;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Handlers.Features.Doctors.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Doctors;

public sealed record class CreateDoctorRequest(
    string? DoctorTitle,
    string? FirstName,
    string? SecondName,
    string? LastName,
    string? LicenseNumber,
    Guid? SpecializationId
);

public static class CreateDoctorEndpoint
{
    public static RouteGroupBuilder MapCreateDoctor(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            CreateDoctorRequest req,
            CreateDoctorHandler handler,
            CancellationToken ct,
            HttpContext ctx
        ) =>
        {
            
            var nameResult = FullName.Create(req.FirstName, req.LastName, req.SecondName);
            var licenseResult = LicenseNumber.Create(req.LicenseNumber);
            var titleResult = DoctorTitle.Create(req.DoctorTitle);
            var specIdResult = SpecializationId.FromGuid(req.SpecializationId);

            var errors = ErrorOrHelpers.CombineErrors(nameResult, licenseResult, titleResult, specIdResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new CreateDoctorCommand(
                titleResult.Value,
                nameResult.Value,
                licenseResult.Value,
                specIdResult.Value
            );
            var result = await handler.HandleAsync(cmd, ct);

            return result.ToCreated(ctx, id => $"/api/doctors/{id}");
        });

        return group;
    }
}