using ErrorOr;
using MyClinic.Domain.Features.Appointments.Errors;

namespace MyClinic.Domain.Features.Appointments.ValueObjects;

public sealed record DateTimeRange
{
    public DateTime Start { get; }
    public DateTime End { get; }

    private DateTimeRange() { }
    private DateTimeRange(DateTime start, DateTime end)
        => (Start, End) = (start, end);

    public static ErrorOr<DateTimeRange> Create(DateTime start, DateTime end)
    {
        var errors = new List<Error>();
        if (start.Date != end.Date)
            errors.Add(AppointmentErrors.DateTimeRange.SameDateRequired);
        if (start.TimeOfDay >= end.TimeOfDay)
            errors.Add(AppointmentErrors.DateTimeRange.StartTimeBeforeEndTimeRequired);

        if (errors.Count > 0)
            return errors;

        return new DateTimeRange(start, end);
    }
}