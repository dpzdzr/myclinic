using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Domain.Features.Availabilities.Entity;

public sealed class AvailabilityRule : AuditableEntity
{
    public AvailabilityRuleId Id { get; private set; } = null!;
    public DoctorId DoctorId { get; private set; } = null!;
    public SlotMinutes SlotMinutes { get; private set; } = null!;
    public Weekday DayOfWeek { get; private set; } = null!;
    public DateRange DateRange { get; private set; } = null!;
    public TimeRange TimeRange { get; private set; } = null!;

    private AvailabilityRule() { }
    private AvailabilityRule(AvailabilityRuleId id, DoctorId doctorId, SlotMinutes slotMinutes, Weekday dayOfWeek, DateRange dateRange, TimeRange timeRange)
        => (Id, DoctorId, SlotMinutes, DayOfWeek, DateRange, TimeRange) = (id, doctorId, slotMinutes, dayOfWeek, dateRange, timeRange);

    public static AvailabilityRule Create(DoctorId doctorId, SlotMinutes slotMinutes, Weekday dayOfWeek, DateRange dateRange, TimeRange timeRange)
        => new(AvailabilityRuleId.New(), doctorId, slotMinutes, dayOfWeek, dateRange, timeRange);

    public bool AppliesOn(DateOnly date)
        => DateRange.Contains(date) && date.DayOfWeek == DayOfWeek.Day;
    public bool Overlaps(AvailabilityRule other)
        => DoctorId == other.DoctorId
            && DayOfWeek == other.DayOfWeek
            && RangesOverlap(DateRange, other.DateRange)
            && TimesOverlap(TimeRange, other.TimeRange);

    private static bool RangesOverlap(DateRange a, DateRange b)
        => a.Start <= b.End && b.Start <= a.End;
    private static bool TimesOverlap(TimeRange a, TimeRange b)
        => a.Start < b.End && b.Start < a.End;
}