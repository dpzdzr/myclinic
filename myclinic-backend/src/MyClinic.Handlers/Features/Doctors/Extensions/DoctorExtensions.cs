using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Handlers.Features.Doctors.Responses;
using MyClinic.Handlers.Features.Specializations.Responses;

namespace MyClinic.Handlers.Features.Doctors.Extensions;

internal static class DoctorExtensions
{
    internal static DoctorResponse ToResponse(
        this Doctor doctor,
        IReadOnlyList<SpecializationResponse> specs)
    {
        return new DoctorResponse(
            doctor.Id.Value,
            doctor.Title.Title,
            doctor.FullName.First,
            doctor.FullName.Second,
            doctor.FullName.Last,
            doctor.License.Value,
            specs
        );            
    }
} 