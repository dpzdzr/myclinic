using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public sealed class AvailabilityRuleRepository(AppDbContext context) : IAvailabilityRuleRepository
{
    private readonly AppDbContext _context = context;
    public async Task AddAsync(
        AvailabilityRule rule,
        CancellationToken ct = default
    )
    {
        await _context.AvailabilityRules.AddAsync(rule, ct);
    }

    public void Delete(
        AvailabilityRule rule
    )
    {
        _context.AvailabilityRules.Remove(rule);
    }

    public async Task<bool> ExistsByIdAsync(
        AvailabilityRuleId id,
        CancellationToken ct = default
    )
    {
        return await _context.AvailabilityRules.AnyAsync(r => r.Id == id, ct);
    }

    public async Task<(IReadOnlyList<AvailabilityRule> Rules, int TotalCount)> GetPagedByDoctorIdAsync(
        int page,
        int pageSize,
        DoctorId doctorId,
        DateOnly? fromDate,
        DateOnly? toDate,
        DayOfWeek? day,
        bool? desc,
        CancellationToken ct = default
    )
    {
        var query = _context.AvailabilityRules
            .AsNoTracking()
            .Where(r => r.DoctorId == doctorId);

        if (fromDate is not null)
            query = query.Where(r => r.DateRange.End >= fromDate.Value);

        if (toDate is not null)
            query = query.Where(r => r.DateRange.Start <= toDate.Value);

        if (day is not null)
            query = query.Where(r => r.DayOfWeek.Day == day);

        query = desc == true
            ? query
                .OrderByDescending(r => r.DateRange.Start)
                .ThenByDescending(r => r.TimeRange.Start)
                .ThenByDescending(r => r.DayOfWeek.Day)
            : query
                .OrderBy(r => r.DateRange.Start)
                .ThenBy(r => r.TimeRange.Start)
                .ThenBy(r => r.DayOfWeek.Day);

        return await query.Paginate(page, pageSize, ct);
    }

    public async Task<AvailabilityRule?> GetByIdAsync(
        AvailabilityRuleId id,
        CancellationToken ct = default
    )
    {
        return await _context.AvailabilityRules.FindAsync([id], ct);
    }

    public async Task<bool> HasOverlapAsync(
        DoctorId doctorId,
        Weekday day,
        DateRange dateRange,
        TimeRange timeRange,
        CancellationToken ct = default
    )
    {
        var startDate = dateRange.Start;
        var endDate = dateRange.End;
        var startTime = timeRange.Start;
        var endTime = timeRange.End;

        return await _context.AvailabilityRules
            .AsNoTracking()
            .Where(r => r.DoctorId == doctorId)
            .Where(r => r.DayOfWeek.Day == day.Day)
            .Where(r => r.DateRange.Start <= endDate && startDate <= r.DateRange.End)
            .Where(r => r.TimeRange.Start < endTime && startTime < r.TimeRange.End)
            .AnyAsync(ct);
    }

    public async Task<AvailabilityRule?> GetByDoctorAndDateTimeRange(
        DoctorId doctorId,
        DateTime from,
        DateTime to,
        CancellationToken ct = default
    )
    {

        return await _context.AvailabilityRules
            .AsNoTracking()
            .Where(r => r.DoctorId == doctorId)
            .Where(r => r.DateRange.Start <= DateOnly.FromDateTime(from) &&
                r.DateRange.End >= DateOnly.FromDateTime(to))
            .Where(r => r.TimeRange.Start <= TimeOnly.FromDateTime(from) &&
                r.TimeRange.End >= TimeOnly.FromDateTime(to))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<AvailabilityRule>> GetByDoctorAndDate(
        DoctorId doctorId,
        DateOnly date,
        CancellationToken ct = default
    )
    {
        return await _context.AvailabilityRules
            .AsNoTracking()
            .Where(r => r.DoctorId == doctorId)
            .Where(r => r.DateRange.Start <= date && r.DateRange.End >= date)
            .Where(r => r.DayOfWeek.Day == date.DayOfWeek)
            .OrderBy(r => r.TimeRange.Start)
            .ToListAsync(ct);
    }
}
