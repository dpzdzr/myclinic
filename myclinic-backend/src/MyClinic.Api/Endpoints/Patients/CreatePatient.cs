using MyClinic.Api.Helpers;
using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Patients.ValueObjects;
using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Handlers.Features.Patients.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Patients;

public sealed record class CreatePatientRequest(
    string FirstName,
    string? SecondName,
    string LastName,
    string Pesel,
    string Street,
    string HouseNumber,
    string? ApartmentNumber,
    Guid PostalCodeId
);

public static class CreatePatientEndpoint
{
    public static RouteGroupBuilder MapCreatePatient(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (
            CreatePatientRequest req,
            CreatePatientHandler handler,
            CancellationToken ct,
            HttpContext ctx) =>
        {
            var postalCodeIdResult = PostalCodeId.FromGuid(req.PostalCodeId);
            if (postalCodeIdResult.IsError)
                return postalCodeIdResult.Errors.ToProblemHttpResult(ctx);

            var fullNameResult = FullName.Create(req.FirstName, req.LastName, req.SecondName);
            var peselResult = Pesel.Create(req.Pesel);
            var addressResult = Address.Create(req.Street, req.HouseNumber, req.ApartmentNumber, postalCodeIdResult.Value);

            var errors = ErrorOrHelpers.CombineErrors(fullNameResult, peselResult, addressResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new CreatePatientCommand(
                fullNameResult.Value,
                peselResult.Value,
                addressResult.Value
            );

            var result = await handler.HandleAsync(cmd, ct);

            return result.ToCreated(ctx, id => $"/api/patients/{id}");
        });

        return group;
    }
}