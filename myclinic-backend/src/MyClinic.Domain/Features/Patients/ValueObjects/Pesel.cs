using System.Diagnostics;
using System.Text.RegularExpressions;
using ErrorOr;
using MyClinic.Domain.Features.Patients.Errors;

namespace MyClinic.Domain.Features.Patients.ValueObjects;

public sealed record class Pesel
{
    public string Value { get; } = null!;

    private Pesel() { }
    private Pesel(string value)
        => Value = value;

    public static ErrorOr<Pesel> Create(string? value)
    {
        var errors = Validate(value);

        if (errors.Count > 0)
            return errors;

        return new Pesel(value!.Trim());
    }

    public BirthDate GetBirthDate()
    {
        int year = int.Parse(Value.Substring(0, 2));
        int month = int.Parse(Value.Substring(2, 2));
        int day = int.Parse(Value.Substring(4, 2));

        var (century, normalizedMonth) = month switch
        {
            >= 1  and <= 12 => (1900, month),
            >= 21 and <= 32 => (2000, month - 20),
            >= 41 and <= 52 => (2100, month - 40),
            >= 61 and <= 72 => (2200, month - 60),
            >= 81 and <= 92 => (1800, month - 80),
            _ => throw new UnreachableException("Invalid month encoded in PESEL.")
        };

        var date = new DateOnly(century + year, normalizedMonth, day);

        var birthDateResult = BirthDate.Create(date);
        return birthDateResult.Value;
    }

    private static List<Error> Validate(string? raw)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(raw))
        {
            errors.Add(PatientErrors.Pesel.Required);
            return errors;
        }

        var value = raw.Trim();

        if (!Regex.IsMatch(value, @"^\d{11}$"))
        {
            errors.Add(PatientErrors.Pesel.InvalidFormat);
            return errors;
        }

        if (!IsCheckDigitValid(value))
            errors.Add(PatientErrors.Pesel.InvalidCheckDigit);

        return errors;
    }

    private static bool IsCheckDigitValid(string value)
    {
        int[] weights = [1, 3, 7, 9, 1, 3, 7, 9, 1, 3];
        int sum = 0;

        for (int i = 0; i < 10; i++)
        {
            int digit = value[i] - '0';
            int product = digit * weights[i];
            sum += product % 10;
        }

        int calculated = (10 - sum % 10) % 10;
        int actual = value[10] - '0';

        return calculated == actual;
    }
}