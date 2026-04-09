using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Specializations.ValueObjects;

namespace MyClinic.Domain.Features.Specializations.Entity;

public sealed class Specialization : AuditableEntity
{
    public SpecializationId Id { get; private set; } = null!;
    public SpecializationName Name { get; private set; } = null!;

    private Specialization() { }
    private Specialization(SpecializationId id, SpecializationName name)
        => (Id, Name) = (id, name);

    public static Specialization Create(SpecializationId id, SpecializationName name)
        => new(id, name);

    public static Specialization Create(SpecializationName name)
        => new(SpecializationId.New(), name);
}