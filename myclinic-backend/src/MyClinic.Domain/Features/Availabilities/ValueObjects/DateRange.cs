using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Errors;

namespace MyClinic.Domain.Features.Availabilities.ValueObjects;

public sealed record class DateRange
{
    public DateOnly Start { get; }
    public DateOnly End { get; }

    private DateRange() { }
    private DateRange(DateOnly start, DateOnly end)
        => (Start, End) = (start, end);

    public static ErrorOr<DateRange> Create(DateOnly? start, DateOnly? end)
    {
        var errors = Validate(start, end);
        if (errors.Count > 0)
            return errors;

        return new DateRange(start!.Value, end!.Value);
    }
    public bool Contains(DateOnly date)
        => Start <= date && date <= End;

    private static List<Error> Validate(DateOnly? start, DateOnly? end)
    {
        var errors = new List<Error>();

        if (start is null)
            errors.Add(AvailabilityErrors.DateRange.StartRequired);
        if (end is null)
            errors.Add(AvailabilityErrors.DateRange.EndRequired);
        if (start.HasValue && end.HasValue && start > end)
            errors.Add(AvailabilityErrors.DateRange.StartBeforeEnd);

        return errors;
    }
}