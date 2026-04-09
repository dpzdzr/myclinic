using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Domain.Features.Availabilities.Repositories;

public interface IAvailabilityRuleRepository
{
    Task<(IReadOnlyList<AvailabilityRule> Rules, int TotalCount)> GetPagedByDoctorIdAsync(
        int page,
        int pageSize,
        DoctorId doctorId,
        DateOnly? fromDate,
        DateOnly? toDate,
        DayOfWeek? day,
        bool? desc,
        CancellationToken ct = default
    );
    Task<bool> HasOverlapAsync(
        DoctorId doctorId,
        Weekday day,
        DateRange dateRange,
        TimeRange timeRange,
        CancellationToken ct = default
    );
    Task AddAsync(
        AvailabilityRule rule,
        CancellationToken ct = default
    );
    void Delete(
        AvailabilityRule rule
    );
    Task<bool> ExistsByIdAsync(
        AvailabilityRuleId id,
        CancellationToken ct = default
    );
    Task<AvailabilityRule?> GetByIdAsync(
        AvailabilityRuleId id,
        CancellationToken ct = default
    );
    Task<AvailabilityRule?> GetByDoctorAndDateTimeRange(
        DoctorId doctorId,
        DateTime from,
        DateTime to,
        CancellationToken ct = default
    );

    Task<IReadOnlyList<AvailabilityRule>> GetByDoctorAndDate(
        DoctorId doctorId,
        DateOnly date,
        CancellationToken ct = default
    );
}