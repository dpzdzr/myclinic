using System.Globalization;
using ErrorOr;
using MyClinic.Domain.Features.Patients.Errors;

namespace MyClinic.Domain.Features.Patients.ValueObjects;

public sealed record class BirthDate
{
    public DateOnly Value { get; }

    private BirthDate() { }
    private BirthDate(DateOnly value)
        => Value = value;

    public static ErrorOr<BirthDate> Create(DateOnly value)
    {
        var errors = Validate(value);
        if (errors.Count > 0)
            return errors;

        return new BirthDate(value);
    }

    public static ErrorOr<BirthDate> Create(string? rawValue)
    {
        if (string.IsNullOrEmpty(rawValue))
            return PatientErrors.BirthDate.DateRequired;

        if (!DateOnly.TryParse(rawValue, out DateOnly parsed))
            return PatientErrors.BirthDate.InvalidFormat;

        return Create(parsed);
    }

    public int GetCurrentAge()
    {
        var currentDateOnly = DateOnly.FromDateTime(DateTime.UtcNow);
        var currentYear = currentDateOnly.Year;
        var age = currentYear - Value.Year;
        if (new DateOnly(currentYear, Value.Month, Value.Day) > currentDateOnly) --age;

        return age;
    }

    private static List<Error> Validate(DateOnly date)
    {
        var errors = new List<Error>();
        if (date > DateOnly.FromDateTime(DateTime.UtcNow))
            errors.Add(PatientErrors.BirthDate.DateInFuture);
        if (date < DateOnly.FromDateTime(new DateTime(1900, 1, 1)))
            errors.Add(PatientErrors.BirthDate.TooOldDate);

        return errors;
    }
}