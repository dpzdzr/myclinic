using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Errors;

namespace MyClinic.Domain.Features.Availabilities.ValueObjects;

public sealed record class TimeRange
{
    public TimeOnly Start { get; }
    public TimeOnly End { get; }

    private TimeRange() { }
    private TimeRange(TimeOnly from, TimeOnly end)
        => (Start, End) = (from, end);

    public static ErrorOr<TimeRange> Create(TimeOnly? start, TimeOnly? end)
    {
        var errors = Validate(start, end);
        if (errors.Count > 0)
            return errors;

        return new TimeRange(start!.Value, end!.Value);
    }

    private static List<Error> Validate(TimeOnly? start, TimeOnly? end)
    {
        var errors = new List<Error>();

        if (start is null)
            errors.Add(AvailabilityErrors.TimeRange.StartRequired);
        if (end is null)
            errors.Add(AvailabilityErrors.TimeRange.EndRequired);
        if (start.HasValue && end.HasValue && start > end)
            errors.Add(AvailabilityErrors.TimeRange.StartBeforeEnd);

        return errors;
    }
}