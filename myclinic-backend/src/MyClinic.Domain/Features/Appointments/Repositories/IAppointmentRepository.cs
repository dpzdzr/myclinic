using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;

namespace MyClinic.Domain.Features.Appointments.Repositories;

public interface IAppointmentRepository
{
    Task AddAsync(
        Appointment appointment,
        CancellationToken ct = default
    );
    Task<(IReadOnlyList<Appointment> Appts, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        DoctorId? doctorId,
        PatientId? patientId,
        DateOnly? fromDate,
        DateOnly? toDate,
        bool? desc,
        CancellationToken ct = default
    );
    Task<Appointment?> GetByIdAsync(
        AppointmentId id,
        CancellationToken ct = default
    );
    Task<bool> HasOverlapForDoctorAsync(
        Appointment appointment,
        CancellationToken ct = default
    );
    Task<bool> HasOverlapForPatientAsync(
        Appointment appointment,
        CancellationToken ct = default
    );
    Task<IReadOnlyList<Appointment>> GetByDoctorIdAndDate(
        DoctorId doctorId,
        DateOnly date,
        CancellationToken ct = default
    );
}