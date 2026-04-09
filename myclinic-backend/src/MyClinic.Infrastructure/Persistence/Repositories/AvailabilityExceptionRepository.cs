using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Availabilities.ValueObjects;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public sealed class AvailabilityExceptionRepository(AppDbContext context) : IAvailabilityExceptionRepository
{
    private readonly AppDbContext _context = context;
    private DbSet<AvailabilityException> Exceptions => _context.AvailabilityExceptions;

    public async Task AddAsync(AvailabilityException exception, CancellationToken ct = default)
    {
        await Exceptions.AddAsync(exception, ct);
    }

    public void Delete(AvailabilityException exception)
    {
        Exceptions.Remove(exception);
    }

    public async Task<IReadOnlyList<AvailabilityException>> GetByDoctorIdAndDate(
        DoctorId doctorId,
        DateOnly date,
        CancellationToken ct = default
    )
    {
        return await Exceptions
            .AsNoTracking()
            .Where(e => e.DoctorId == doctorId)
            .Where(e => e.DateRange.Start <= date && e.DateRange.End >= date)
            .Where(e => e.DayOfWeek.Day == date.DayOfWeek)
            .OrderBy(e => e.TimeRange.Start)
            .ToListAsync(ct);
    }

    public async Task<AvailabilityException?> GetById(AvailabilityExceptionId id, CancellationToken ct = default)
    {
        return await Exceptions.FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<(IReadOnlyList<AvailabilityException>, int totalCount)> GetPagedByDoctorIdAsync(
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
        var query = Exceptions
            .AsNoTracking()
            .Where(e => e.DoctorId == doctorId);

        if (fromDate is DateOnly from)
            query = query.Where(e => e.DateRange.End >= from);

        if (toDate is DateOnly to)
            query = query.Where(e => e.DateRange.Start <= to);

        if (day is DayOfWeek dayOfWeek)
            query = query.Where(e => e.DayOfWeek.Day == dayOfWeek);

        query = desc == true
            ? query
                .OrderByDescending(e => e.DateRange.Start)
                .ThenByDescending(e => e.TimeRange.Start)
                .ThenByDescending(e => e.DayOfWeek.Day)
            : query
                .OrderBy(e => e.DateRange.Start)
                .ThenBy(e => e.TimeRange.Start)
                .ThenBy(e => e.DayOfWeek.Day);

        return await query.Paginate(page, pageSize, ct);
    }

    public async Task<AvailabilityException?> GetyByDoctorIdAndDateTimeRange(DoctorId doctorId, DateTime from, DateTime to, CancellationToken ct = default)
    {
        var fromDate = DateOnly.FromDateTime(from);
        var toDate = DateOnly.FromDateTime(to);
        var fromTime = TimeOnly.FromDateTime(from);
        var toTime = TimeOnly.FromDateTime(to);

        return await Exceptions
            .AsNoTracking()
            .Where(e => e.DoctorId == doctorId)
            .Where(e => e.DateRange.Start <= toDate &&
                e.DateRange.End >= fromDate)
            .Where(e => e.TimeRange.Start < toTime &&
                e.TimeRange.End > fromTime)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<bool> HasOverlapAsync(AvailabilityException exception, CancellationToken ct = default)
    {
        return await Exceptions
            .AsNoTracking()
            .Where(e => e.DoctorId == exception.DoctorId)
            .Where(e => e.DayOfWeek.Day == exception.DayOfWeek.Day)
            .Where(e => e.DateRange.Start <= exception.DateRange.End && exception.DateRange.Start <= e.DateRange.End)
            .Where(e => e.TimeRange.Start < exception.TimeRange.End && exception.TimeRange.Start < e.TimeRange.End)
            .AnyAsync(ct);
    }
}