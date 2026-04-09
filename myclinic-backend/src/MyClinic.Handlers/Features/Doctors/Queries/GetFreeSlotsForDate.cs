using ErrorOr;
using MyClinic.Domain.Features.Appointments.Repositories;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.Doctors.Responses;

namespace MyClinic.Handlers.Features.Doctors.Queries;

public sealed record GetFreeSlotsForDateQuery(
    DoctorId DoctorId,
    DateOnly Date
);

public sealed class GetFreeSlotsForDateHandler(
    IDoctorRepository doctors,
    IAppointmentRepository appointments,
    IAvailabilityRuleRepository rules,
    IAvailabilityExceptionRepository exceptions
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IAppointmentRepository _appointments = appointments;
    private readonly IAvailabilityRuleRepository _rules = rules;
    private readonly IAvailabilityExceptionRepository _exceptions = exceptions;

    public async Task<ErrorOr<IReadOnlyList<SlotResponse>>> HandleAsync(
       GetFreeSlotsForDateQuery query,
       CancellationToken ct
    )
    {
        if (!await _doctors.ExistsByIdAsync(query.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        var rules = await _rules.GetByDoctorAndDate(query.DoctorId, query.Date, ct);
        if (!rules.Any())
            return new List<SlotResponse>();

        var exceptions = await _exceptions.GetByDoctorIdAndDate(query.DoctorId, query.Date, ct);
        var appointments = await _appointments.GetByDoctorIdAndDate(query.DoctorId, query.Date, ct);

        var dayStart = query.Date.ToDateTime(TimeOnly.MinValue);
        var busy = new List<(DateTime Start, DateTime End)>();

        foreach (var a in appointments)
            busy.Add((a.DateTimeRange.Start, a.DateTimeRange.End));

        foreach (var ex in exceptions)
        {
            var exStart = query.Date.ToDateTime(ex.TimeRange.Start);
            var exEnd = query.Date.ToDateTime(ex.TimeRange.End);

            if (exEnd > exStart)
                busy.Add((exStart, exEnd));
        }

        busy.Sort((x, y) => x.Start.CompareTo(y.Start));

        var result = new List<SlotResponse>();

        foreach (var rule in rules)
        {
            var minutes = rule.SlotMinutes.Value;
            if (minutes <= 0) continue;

            var windowStart = query.Date.ToDateTime(rule.TimeRange
            .Start);
            var windowEnd = query.Date.ToDateTime(rule.TimeRange.End);

            var step = TimeSpan.FromMinutes(minutes);

            for (var slotStart = windowStart; slotStart + step <= windowEnd; slotStart= slotStart.Add(step))
            {
                var slotEnd = slotStart + step;
                if (!OverlapsAny(slotStart, slotEnd, busy))
                    result.Add(new SlotResponse(slotStart, slotEnd));
            }
        }

        return result
            .Distinct()
            .OrderBy(s => s.Start)
            .ToList();
    }

    private static bool OverlapsAny(DateTime start, DateTime end, List<(DateTime Start, DateTime End)> busy)
    {
        foreach (var (Start, End) in busy)
        {
            if (End <= start) continue;
            if (Start >= end) break;
            return true;
        }
        return false;
    }
}