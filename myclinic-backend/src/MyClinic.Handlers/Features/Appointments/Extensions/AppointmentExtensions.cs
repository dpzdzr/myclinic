using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Handlers.Features.Appointments.Responses;
using MyClinic.Handlers.Features.Doctors.Responses;
using MyClinic.Handlers.Features.Patients.Responses;

namespace MyClinic.Handlers.Features.Appointments.Extensions;

internal static class AppointmentExtensions
{
    internal static AppointmentResponse ToResponse(this Appointment appt)
    {
        return new(
            appt.Id.Value,
            appt.DoctorId.Value,
            appt.PatientId.Value,
            appt.DateTimeRange.Start,
            appt.DateTimeRange.End,
            appt.Prescription?.Text,
            appt.Status.ToString()
        );
    }

    internal static AppointmentDetailsResponse ToDetailsResponse(
        this Appointment appt,
        DoctorResponse doctorResponse,
        PatientResponse patientResponse
    )
    {
        return new(
            appt.Id.Value,
            doctorResponse,
            patientResponse,
            appt.DateTimeRange.Start,
            appt.DateTimeRange.End,
            appt.Prescription?.Text,
            appt.Status.ToString()
        );
    }
}
