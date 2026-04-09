using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Handlers.Features.Patients.Responses;
using MyClinic.Handlers.Features.PostalCodes.Responses;

namespace MyClinic.Handlers.Features.Patients.Extensions;

public static class PatientExtensions
{
    public static PatientResponse ToResponse(
        this Patient patient,
        PostalCodeResponse postalCodeResponse
    )
    {
        return new(
            patient.Id.Value,
            patient.FullName.First,
            patient.FullName.Second,
            patient.FullName.Last,
            patient.Pesel.Value,
            patient.Address.Street,
            patient.Address.HouseNumber,
            patient.Address.ApartmentNumber,
            postalCodeResponse,
            patient.BirthDate.Value
        );
    }
}