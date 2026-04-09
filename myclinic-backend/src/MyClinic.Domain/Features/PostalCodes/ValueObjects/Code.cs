using System.Text.RegularExpressions;
using ErrorOr;
using MyClinic.Domain.Features.PostalCodes.Errors;

namespace MyClinic.Domain.Features.PostalCodes.ValueObjects;

public sealed record class Code
{
    public string Value { get; } = null!;

    private Code() { }
    private Code(string value)
        => Value = value;

    public static ErrorOr<Code> Create(string? value)
    {
        var errors = Validate(value);

        if (errors.Count > 0)
            return errors;

        return new Code(value!);
    }

    private static List<Error> Validate(string? value)
    {
        var errors = new List<Error>();
        if (string.IsNullOrEmpty(value))
        {
            errors.Add(PostalCodeErrors.Code.Required);
            return errors;
        }

        if (!Regex.IsMatch(value, @"^\d{2}-\d{3}$"))
            errors.Add(PostalCodeErrors.Code.InvalidFormat);

        return errors;
    }
}