using ErrorOr;
using MyClinic.Domain.Features.Appointments.Errors;

namespace MyClinic.Domain.Features.Appointments.ValueObjects;


public enum AppointmentStatusEnum
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3,
    NoShow = 4
}

public sealed record class AppointmentStatus
{
    public AppointmentStatusEnum Value { get; }

    private AppointmentStatus() { }
    private AppointmentStatus(AppointmentStatusEnum value)
        => Value = value;

    public static AppointmentStatus Scheduled { get; } = new(AppointmentStatusEnum.Scheduled);
    public static AppointmentStatus Completed { get; } = new(AppointmentStatusEnum.Completed);
    public static AppointmentStatus Cancelled { get; } = new(AppointmentStatusEnum.Cancelled);
    public static AppointmentStatus NoShow { get; } = new(AppointmentStatusEnum.NoShow);

    public static IReadOnlyList<AppointmentStatus> All
        => [Scheduled, Completed, Cancelled, NoShow];

    public static ErrorOr<AppointmentStatus> From(AppointmentStatusEnum value)
    {
        var status = All.Single(s => s.Value == value);

        return status is null
            ? AppointmentErrors.Status.InvalidStatus
            : status;
    }

    public static ErrorOr<AppointmentStatus> From(int value)
    {
        if (Enum.IsDefined(typeof(AppointmentStatusEnum), value) is false)
            return AppointmentErrors.Status.InvalidStatus;
        
        return From((AppointmentStatusEnum)value);
    }

    public static ErrorOr<AppointmentStatus> Parse(string value)
    {
        var result = Enum.TryParse<AppointmentStatusEnum>(value, ignoreCase: true, out var statusEnum);

        return result is false
            ? AppointmentErrors.Status.InvalidStatus
            : From(statusEnum);
    }

    public override string ToString()
        => Value.ToString();
}