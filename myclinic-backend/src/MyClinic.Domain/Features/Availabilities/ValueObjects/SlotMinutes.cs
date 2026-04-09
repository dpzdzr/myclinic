using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Errors;

namespace MyClinic.Domain.Features.Availabilities.ValueObjects;

public sealed record class SlotMinutes
{
    public int Value { get; }
    private SlotMinutes() { }
    private SlotMinutes(int value)
        => Value = value;

    public static ErrorOr<SlotMinutes> Create(int value)
    {
        if (value <= 0)
            return AvailabilityErrors.SlotMinutes.InvalidValue;

        return new SlotMinutes(value);
    }
}