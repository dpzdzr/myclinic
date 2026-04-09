using ErrorOr;
using MyClinic.Domain.Features.Appointments.Errors;

namespace MyClinic.Domain.Features.Appointments.ValueObjects;

public record class Prescription
{
    public string Text { get; } = string.Empty;

    private Prescription() { }
    private Prescription(string text) => Text = text;

    public static ErrorOr<Prescription> Create(string? text)
    {
        if (text is null) return AppointmentErrors.Prescription.NullError;

        return new Prescription(text);
    }
}