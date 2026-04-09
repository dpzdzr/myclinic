using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Handlers.Features.Specializations.Responses;

namespace MyClinic.Handlers.Features.Specializations.Extensions;

public static class SpecializationExtensions
{
    public static SpecializationResponse ToResponse(this Specialization spec)
    {
        return new(spec.Id.Value, spec.Name.Name);
    }
}