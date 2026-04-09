using MyClinic.Domain.Features.Specializations.Entity;

namespace MyClinic.Handlers.Features.Specializations.Responses;

public sealed record class SpecializationResponse(Guid Id, string Name)
{
    public static SpecializationResponse FromDomain(Specialization spec)
    {
        return new(spec.Id.Value, spec.Name.Name);
    }
}
