using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Doctors.ValueObjects;

namespace MyClinic.Domain.Features.Doctors.Entity;

public sealed class Doctor : AuditableEntity
{
    public DoctorId Id { get; private set; } = null!;
    public DoctorTitle Title { get; private set; } = null!;
    public FullName FullName { get; private set; } = null!;
    public LicenseNumber License { get; private set; } = null!;

    private Doctor() { }
    private Doctor(DoctorId id, DoctorTitle title, FullName name, LicenseNumber license)
        => (Id, Title, FullName, License) = (id, title, name, license);

    public static Doctor Create(FullName name, DoctorTitle title, LicenseNumber license)
        => new(DoctorId.New(), title, name, license);

    public void ChangeLicenseNumber(LicenseNumber newLicense)
        => License = newLicense;

    public void ChangeFullName(FullName fullName)
        => FullName = fullName;
}
