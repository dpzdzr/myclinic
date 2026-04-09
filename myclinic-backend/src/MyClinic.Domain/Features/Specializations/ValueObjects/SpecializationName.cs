using ErrorOr;
using MyClinic.Domain.Features.Specializations.Errors;

namespace MyClinic.Domain.Features.Specializations.ValueObjects;

public sealed record class SpecializationName
{
    public string Name { get; private set; } = null!;

    private SpecializationName() { }
    private SpecializationName(string name)
        => Name = name;

    public static ErrorOr<SpecializationName> Create(string? name)
    {
        if (string.IsNullOrEmpty(name))
            return SpecializationErrors.SpecializationName.NameRequired;

        return new SpecializationName(name);
    }
}