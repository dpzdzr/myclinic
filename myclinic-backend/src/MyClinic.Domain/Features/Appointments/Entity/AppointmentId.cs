using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.Appointments.Entity;

public sealed record class AppointmentId(Guid Value)
    : EntityId<AppointmentId>(Value)
{
    public static ErrorOr<AppointmentId> FromGuid(Guid value)
        => Create(value, g => new AppointmentId(g));

    public static AppointmentId New()
        => new(Guid.NewGuid());
}