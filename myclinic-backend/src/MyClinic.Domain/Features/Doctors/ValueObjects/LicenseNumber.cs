using System.Text.RegularExpressions;
using ErrorOr;
using MyClinic.Domain.Features.Doctors.Errors;

namespace MyClinic.Domain.Features.Doctors.ValueObjects;

public sealed record class LicenseNumber
{
    public string Value { get; } = null!;

    private LicenseNumber() { }
    private LicenseNumber(string value)
        => Value = value;

    public static ErrorOr<LicenseNumber> Create(string? value)
    {
        var errors = Validate(value);

        if (errors.Count > 0)
            return errors;

        return new LicenseNumber(value!.Trim());
    }

    private static List<Error> Validate(string? raw)
    {
        var errors = new List<Error>();
        if (string.IsNullOrWhiteSpace(raw))
        {
            errors.Add(DoctorErrors.LicenseNumber.Required);
            return errors;
        }

        var value = raw.Trim();

        if (!Regex.IsMatch(value, @"^[1-9]\d{6}$"))
        {
            errors.Add(DoctorErrors.LicenseNumber.InvalidFormat);
            return errors;
        }

        if (!IsCheckDigitValid(value))
            errors.Add(DoctorErrors.LicenseNumber.InvalidCheckDigit);

        return errors;
    }
    private static bool IsCheckDigitValid(string value)
    {
        int[] weights = [1, 2, 3, 4, 5, 6];
        int sum = 0;

        for (int i = 0; i < weights.Length; i++)
        {
            int digit = value[i + 1] - '0';
            sum += digit * weights[i];
        }

        int calculated = sum % 11;
        int actual = value[0] - '0';

        return calculated == actual;
    }
}