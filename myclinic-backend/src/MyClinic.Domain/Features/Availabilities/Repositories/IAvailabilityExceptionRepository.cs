using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Domain.Features.Availabilities.Repositories;

public interface IAvailabilityExceptionRepository
{
    Task<AvailabilityException?> GetById(
        AvailabilityExceptionId id,
        CancellationToken ct = default
    );
    Task<(IReadOnlyList<AvailabilityException>, int totalCount)> GetPagedByDoctorIdAsync(
        int page,
        int pageSize,
        DoctorId doctorId,
        DateOnly? fromDate,
        DateOnly? toDate,
        DayOfWeek? day,
        bool? desc,
        CancellationToken ct = default
    );
    Task AddAsync(
        AvailabilityException exception,
        CancellationToken ct = default
    );
    Task<bool> HasOverlapAsync(
        AvailabilityException exception,
        CancellationToken ct = default
    );
    void Delete(
        AvailabilityException exception
    );
    Task<AvailabilityException?> GetyByDoctorIdAndDateTimeRange(
        DoctorId doctorId,
        DateTime from,
        DateTime to,
        CancellationToken ct = default
    );
    Task<IReadOnlyList<AvailabilityException>> GetByDoctorIdAndDate(
        DoctorId doctorId,
        DateOnly date,
        CancellationToken ct = default
    );
}
