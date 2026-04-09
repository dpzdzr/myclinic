using ErrorOr;
using MyClinic.Domain.Features.PostalCodes.Errors;

namespace MyClinic.Domain.Features.PostalCodes.ValueObjects;

public sealed record class City
{
    public string Value { get; } = null!;

    private City() { }
    private City(string value)
        => Value = value;

    public static ErrorOr<City> Create(string? value)
    {
        var errors = Validate(value);

        if (errors.Count > 0)
            return errors;

        return new City(value!);
    }

    private static List<Error> Validate(string? value)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(value))
            errors.Add(PostalCodeErrors.City.Required);

        return errors;
    }
}