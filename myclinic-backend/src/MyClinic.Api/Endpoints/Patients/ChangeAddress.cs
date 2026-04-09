using MyClinic.Api.Helpers;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.Patients.ValueObjects;
using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Handlers.Features.Patients.Commands;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Api.Endpoints.Patients;

public sealed record class ChangePatientAddressRequest(
    string Street,
    string HouseNumber,
    string? ApartmentNumber,
    Guid PostalCodeId
);

public static class ChangeAddressEndpoint
{
    public static RouteGroupBuilder MapChangePatientAddress(this RouteGroupBuilder group)
    {
        group.MapPut("/{patientId}/address", async (
            Guid patientId,
            ChangePatientAddressRequest req,
            ChangePatientAddressHandler handler,
            HttpContext ctx,
            CancellationToken ct = default
        ) =>
        {
            var postalCodeIdResult = PostalCodeId.FromGuid(req.PostalCodeId);
            if (postalCodeIdResult.IsError)
                return postalCodeIdResult.Errors.ToProblemHttpResult(ctx);

            var patientIdResult = PatientId.FromGuid(patientId);
            var addressResult = Address.Create(
                req.Street,
                req.HouseNumber,
                req.ApartmentNumber,
                postalCodeIdResult.Value
            );

            var errors = ErrorOrHelpers.CombineErrors(patientIdResult, addressResult);
            if (errors.Count > 0)
                return errors.ToProblemHttpResult(ctx);

            var cmd = new ChangePatientAddressCommand(patientIdResult.Value, addressResult.Value);
            var result = await handler.HandleAsync(cmd, ct);

            return result.ToNoContent(ctx);
        });

        return group;
    }
}