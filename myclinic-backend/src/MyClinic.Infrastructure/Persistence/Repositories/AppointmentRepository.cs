using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Infrastructure.Persistence.Repositories;

public class AppointmentRepository(AppDbContext context) : IAppointmentRepository
{
    private readonly AppDbContext _context = context;
    private DbSet<Appointment> Appointments => _context.Appointments;

    public async Task AddAsync(Appointment appointment, CancellationToken ct = default)
    {
        await Appointments.AddAsync(appointment, ct);
    }

    public async Task<IReadOnlyList<Appointment>> GetByDoctorIdAndDate(
        DoctorId doctorId,
        DateOnly date,
        CancellationToken ct = default
    )
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var nextDayStart = dayStart.AddDays(1);

        return await Appointments
            .AsNoTracking()
            .Where(a => a.DoctorId == doctorId)
            .Where(a => a.DateTimeRange.End > dayStart &&
                a.DateTimeRange.Start < nextDayStart)
            .OrderBy(a => a.DateTimeRange.Start)
            .ToListAsync(ct);
    }

    public async Task<Appointment?> GetByIdAsync(AppointmentId id, CancellationToken ct = default)
    {
        return await Appointments.FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<(IReadOnlyList<Appointment> Appts, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        DoctorId? doctorId,
        PatientId? patientId,
        DateOnly? fromDate,
        DateOnly? toDate,
        bool? desc,
        CancellationToken ct = default
    )
    {
        var query = Appointments.AsNoTracking();

        if (doctorId is not null)
            query = query
                .Where(a => a.DoctorId == doctorId);

        if (patientId is not null)
            query = query
                .Where(a => a.PatientId == patientId);

        if (fromDate is not null)
        {
            var fromDateTime = fromDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(a => a.DateTimeRange.Start >= fromDateTime);
        }

        if (toDate is not null)
        {
            var toDateTime = toDate.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(a => a.DateTimeRange.Start <= toDateTime);
        }

        query = desc == true
            ? query.OrderByDescending(r => r.DateTimeRange.Start)
            : query.OrderBy(r => r.DateTimeRange.Start);

        return await query.Paginate(page, pageSize, ct);
    }

    public async Task<bool> HasOverlapForDoctorAsync(
        Appointment appointment,
        CancellationToken ct = default
    )
    {
        return await Appointments
            .AsNoTracking()
            .Where(a => a.Id != appointment.Id)
            .Where(a => a.DoctorId == appointment.DoctorId)
            .Where(a => a.DateTimeRange.Start < appointment.DateTimeRange.End &&
                a.DateTimeRange.End > appointment.DateTimeRange.Start)
            .AnyAsync(ct);
    }

    public async Task<bool> HasOverlapForPatientAsync(
        Appointment appointment,
        CancellationToken ct = default
    )
    {
        return await Appointments
            .AsNoTracking()
            .Where(a => a.Id != appointment.Id)
            .Where(a => a.PatientId == appointment.PatientId)
            .Where(a => a.DateTimeRange.Start < appointment.DateTimeRange.End &&
                a.DateTimeRange.End > appointment.DateTimeRange.Start)
            .AnyAsync(ct);
    }
}