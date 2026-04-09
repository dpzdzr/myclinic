// using MyClinic.Api.Helpers;
// using MyClinic.Handlers.Features.Patients.Commands;

// namespace MyClinic.Api.Endpoints.Patients;

// public sealed record UpdatePatientRequest
// (
//     string? FirstName,
//     string? SecondName,
//     string? LastName,
//     string? Pesel,
//     string? Street,
//     string? HouseNumber,
//     string? ApartmentNumber,
//     Guid? PostalCodeId,
//     string? BirthDate
// );

// public static class UpdatePatientEndpoint
// {
//     public static RouteGroupBuilder MapUpdatePatient(this RouteGroupBuilder group)
//     {
//         group.MapPatch("/{id:guid}", async (
//             Guid id,
//             UpdatePatientRequest req,
//             UpdatePatientHandler handler,
//             CancellationToken ct,
//             HttpContext ctx
//             ) =>
//         {
//             var cmd = new UpdatePatientCommand(
//                 id,
//                 req.FirstName, req.SecondName, req.LastName,
//                 req.Pesel,
//                 req.Street, req.HouseNumber, req.ApartmentNumber, req.PostalCodeId,
//                 req.BirthDate
//             );

//             var result = await handler.HandleAsync(cmd, ct);

//             return result.ToHttpResult(ctx);
//         });

//         return group;
//     }
// }