using ErrorOr;

namespace MyClinic.Domain.Features.Availabilities.Errors;

public static class AvailabilityErrors
{
    public static class AvailabilityRule
    {
        public static readonly Error Overlaps = Error.Validation(
            code: "AvailabilityRule.Validation.Overlaps",
            description: "Availability rule overlaps with other.");

        public static readonly Error NotFound = Error.NotFound(
            code: "AvailabilityRule.NotFound",
            description: "Availability rule with given ID not found."
        );
    }

    public static class AvailabilityException
    {
        public static readonly Error Overlaps = Error.Validation(
            code: "AvailabilityException.Validation.Overlaps",
            description: "Availability exception overlaps with other.");

        public static readonly Error NotFound = Error.NotFound(
            code: "AvailabilityException.NotFound",
            description: "Availability exception with given ID not found."
        );
    }

    public static class DoctorId
    {
        public static readonly Error NotFound = Error.NotFound(
            code: "AvailabilityRule.DoctorId.NotFound",
            description: "Doctor with this ID does not have rule with given ID."
        );
    }

    public static class DateRange
    {
        public static readonly Error StartBeforeEnd = Error.Validation(
            code: "DateRange.Validation.StartBeforeEnd",
            description: "'Start' value must be before 'End' value.");

        public static readonly Error StartRequired = Error.Validation(
            code: "DateRange.Validation.StartRequired",
            description: "'Start' value is required.");

        public static readonly Error EndRequired = Error.Validation(
            code: "DateRange.Validation.EndRequired",
            description: "'End' value is required.");
    }

    public static class TimeRange
    {
        public static readonly Error StartBeforeEnd = Error.Validation(
            code: "TimeRange.Validation.StartBeforeEnd",
            description: "'Start' value must be before 'End' value.");

        public static readonly Error StartRequired = Error.Validation(
            code: "TimeRange.Validation.StartRequired",
            description: "'Start' value is required.");

        public static readonly Error EndRequired = Error.Validation(
            code: "TimeRange.Validation.EndRequired",
            description: "'End' value is required.");
    }

    public static class SlotMinutes
    {
        public static readonly Error InvalidValue = Error.Validation(
            code: "SlotMinutes.Validation.InvalidValue",
            description: "Invalid value for slot minutes"
        );
    }

    public static class Weekday
    {
        public static readonly Error Required = Error.Validation(
            code: "Weekday.Validation.Required",
            description: "Day of week is required."
        );
    }
}