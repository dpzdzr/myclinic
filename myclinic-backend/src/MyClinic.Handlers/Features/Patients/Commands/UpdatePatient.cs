// using ErrorOr;
// using MyClinic.Domain.Common;
// using MyClinic.Domain.Features.Patients.Entity;
// using MyClinic.Domain.Features.Patients.Errors;
// using MyClinic.Domain.Features.Patients.Repositories;
// using MyClinic.Domain.Features.Patients.ValueObjects;
// using MyClinic.Domain.Features.PostalCodes.Entity;
// using MyClinic.Domain.Features.PostalCodes.Errors;
// using MyClinic.Domain.Features.PostalCodes.Repositories;
// using MyClinic.Handlers.Abstractions;
// using MyClinic.Handlers.Features.Patients.Responses;
// using MyClinic.Handlers.Features.PostalCodes.Responses;

// namespace MyClinic.Handlers.Features.Patients.Commands;

// public sealed record UpdatePatientCommand(
//     Guid Id,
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

// public class UpdatePatientHandler(IPatientRepository patientRepo, IPostalCodeRepository postalsRepo, IUnitOfWork uow)
// {
//     private readonly IPatientRepository _patientRepo = patientRepo;
//     private readonly IPostalCodeRepository _postalsRepo = postalsRepo;
//     private readonly IUnitOfWork _uow = uow;

//     public async Task<ErrorOr<PatientResponse>> HandleAsync(UpdatePatientCommand cmd, CancellationToken ct)
//     {
//         var mapResult = MapCommandToVOs(cmd);

//         if (mapResult.IsError)
//             return mapResult.Errors;

//         (PatientId? id,
//          FullName? fullName,
//          Address? address,
//          Pesel? pesel,
//          BirthDate? birthDate) = mapResult.Value;

//         var patient = await _patientRepo.GetByIdAsync(id!, ct);
//         if (patient is null)
//             return PatientErrors.Patient.NotFoundById;

//         var errors = new List<Error>();
//         if (fullName is not null)
//             patient.ChangeFullName(fullName);
//         if (address is not null)
//         {
//             if (await _postalsRepo.ExistsAsync(address.PostalCodeId, ct))
//                 patient.ChangeAddress(address);
//             else
//                 errors.Add(PostalCodeErrors.PostalCode.NotFound);
//         }
//         if (pesel is not null)
//         {
//             if (await _patientRepo.ExistsByPeselAsync(pesel, ct))
//                 errors.Add(PatientErrors.Patient.PeselAlreadyExists);
//             else
//                 patient.ChangePesel(pesel);
//         }

//         if (errors.Count != 0)
//             return errors;

//         await _uow.SaveChangesAsync(ct);

//         var postal = PostalCodeResponse.FromDomain(
//             (await _postalsRepo.GetByIdAsync(patient.Address.PostalCodeId, ct))!);
//         return PatientResponse.FromDomain(patient, postal);
//     }

//     private static ErrorOr<(PatientId?, FullName?, Address?, Pesel?, BirthDate?)> MapCommandToVOs
//     (UpdatePatientCommand cmd)
//     {
//         var errors = new List<Error>();

//         PatientId? id = null;
//         FullName? fullName = null;
//         Address? address = null;
//         Pesel? pesel = null;
//         BirthDate? birthDate = null;

//         var patientIdResult = PatientId.FromGuid(cmd.Id);
//         if (patientIdResult.IsError)
//             errors.AddRange(patientIdResult.Errors);
//         else
//             id = patientIdResult.Value;

//         var wantsFullNameUpdate =
//             cmd.FirstName is not null ||
//             cmd.SecondName is not null ||
//             cmd.LastName is not null;

//         if (wantsFullNameUpdate)
//         {
//             var fullNameResult = FullName.Create(cmd.FirstName, cmd.LastName, cmd.SecondName);

//             if (fullNameResult.IsError)
//                 errors.AddRange(fullNameResult.Errors);
//             else
//                 fullName = fullNameResult.Value;
//         }

//         var wantsAddressUpdate =
//             cmd.Street is not null ||
//             cmd.HouseNumber is not null ||
//             cmd.ApartmentNumber is not null ||
//             cmd.PostalCodeId is not null;

//         if (wantsAddressUpdate)
//         {
//             PostalCodeId? postalCodeId = null;

//             var postalCodeIdResult = PostalCodeId.FromGuid(cmd.PostalCodeId);
//             if (postalCodeIdResult.IsError)
//                 errors.AddRange(postalCodeIdResult.Errors);
//             else
//                 postalCodeId = postalCodeIdResult.Value;

//             if (postalCodeId is not null)
//             {
//                 var addressResult = Address.Create(cmd.Street, cmd.HouseNumber, cmd.ApartmentNumber, postalCodeId);

//                 if (addressResult.IsError)
//                     errors.AddRange(addressResult.Errors);
//                 else
//                     address = addressResult.Value;
//             }
//         }

//         if (cmd.Pesel is not null)
//         {
//             var peselResult = Pesel.Create(cmd.Pesel);
//             if (peselResult.IsError)
//                 errors.AddRange(peselResult.Errors);
//             else
//                 pesel = peselResult.Value;
//         }

//         if (cmd.BirthDate is not null)
//         {
//             var birthDateResult = BirthDate.Create(cmd.BirthDate);

//             if (birthDateResult.IsError)
//                 errors.AddRange(birthDateResult.Errors);
//             else
//                 birthDate = birthDateResult.Value;
//         }

//         if (errors.Count != 0)
//             return errors;

//         if (fullName is null && pesel is null && address is null && birthDate is null)
//         {
//             return Error.Validation("Patient.NothingToUpdate", "No fields provided to update");
//         }

//         return (id, fullName, address, pesel, birthDate);
//     }
// }