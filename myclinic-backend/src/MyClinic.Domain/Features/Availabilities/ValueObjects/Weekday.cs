using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Errors;

namespace MyClinic.Domain.Features.Availabilities.ValueObjects;

public sealed class Weekday
{
    public DayOfWeek Day { get; }

    public Weekday() { }
    public Weekday(DayOfWeek day)
        => Day = day;
    
    public static ErrorOr<Weekday> Create(DayOfWeek? day)
    {
        if (day is null) 
            return AvailabilityErrors.Weekday.Required;

        return new Weekday(day.Value);
    }
}