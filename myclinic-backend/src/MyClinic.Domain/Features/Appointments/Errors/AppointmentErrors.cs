using ErrorOr;

namespace MyClinic.Domain.Features.Appointments.Errors;

public static class AppointmentErrors
{
    public static class Doctor
    {
        public static readonly Error DoctorNotAvailable = Error.Validation(
            code: "Appointment.Doctor.NotAvailable",
            description: "Doctor is not available for given date and time."
        );
    }

    public static class Appointment
    {
        public static readonly Error NotFound = Error.Validation(
            code: "Appointment.NotFound",
            description: "Appointment not found."
        );
    }

    public static class DateTimeRange
    {
        public static readonly Error StartTimeBeforeEndTimeRequired = Error.Validation(
            code: "Appointment.DateTimeRange.EndBeforeStart",
            description: "Appointment cannot end before it starts.");

        public static readonly Error SameDateRequired = Error.Validation(
            code: "Appointment.DateTimeRange.SameDateRequired",
            description: "Start and end of the appointment must have the same data.");
    }

    public static class Status
    {
        public static readonly Error InvalidStatus = Error.Validation(
            code: "Appointment.Status.Invalid",
            description: "Invalid status value."
        );
    }

    public static class Prescription
    {
        public static readonly Error NullError = Error.Validation(
            code: "Appointment.Prescription.NullErorr",
            description: "Prescription text can not be null."
        );
    }

    public static class Scheduling
    {
        public static readonly Error DoctorCollision = Error.Validation(
            code: "Appointment.Scheduling.DoctorCollision",
            description: "Doctor has already had appointment for given date and time"
        );

        public static readonly Error PatientCollision = Error.Validation(
            code: "Appointment.Scheduling.PatientCollision",
            description: "Patient has already had appointment for given date and time"
        );

        public static readonly Error InvalidSlot = Error.Validation(
            code: "Appointment.Scheduling.InvalidSlot",
            description: "Appointment does not fit doctor availability rule"
        );
    }
}
