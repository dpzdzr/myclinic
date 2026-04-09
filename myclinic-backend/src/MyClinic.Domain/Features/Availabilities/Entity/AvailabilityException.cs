using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Domain.Features.Availabilities.Entity;

public sealed class AvailabilityException : AuditableEntity
{
    public AvailabilityExceptionId Id { get; private set; } = null!;
    public DoctorId DoctorId { get; private set; } = null!;
    public Weekday DayOfWeek { get; private set; } = null!;
    public DateRange DateRange { get; private set; } = null!;
    public TimeRange TimeRange { get; private set; } = null!;

    private AvailabilityException() { }
    private AvailabilityException(
        AvailabilityExceptionId id,
        DoctorId doctorId,
        Weekday dayOfWeek,
        DateRange dateRange,
        TimeRange timeRange
    )
        => (Id, DoctorId, DayOfWeek, DateRange, TimeRange) = (id, doctorId, dayOfWeek, dateRange, timeRange);

    public static AvailabilityException Create(
        DoctorId doctorId,
        Weekday dayOfWeek,
        DateRange dateRange,
        TimeRange timeRange
    )
        => new(AvailabilityExceptionId.New(), doctorId, dayOfWeek, dateRange, timeRange);
}