using MyClinic.Domain.Common;
using MyClinic.Domain.Features.Patients.ValueObjects;

namespace MyClinic.Domain.Features.Patients.Entity;

public sealed class Patient : AuditableEntity
{
    public PatientId Id { get; private set; } = null!;
    public FullName FullName { get; private set; } = null!;
    public Pesel Pesel { get; private set; } = null!;
    public Address Address { get; private set; } = null!;
    public BirthDate BirthDate => Pesel.GetBirthDate();

    private Patient() { }
    private Patient(PatientId id, FullName fullName, Pesel pesel, Address address)
        => (Id, FullName, Pesel, Address) = (id, fullName, pesel, address);

    public static Patient Create(FullName fullName, Pesel pesel, Address address)
        => new(PatientId.New(), fullName, pesel, address);
    public static Patient Create(PatientId id, FullName fullName, Pesel pesel, Address address, BirthDate birthDate)
        => new(id, fullName, pesel, address);

    public void ChangeFullName(FullName fullName)
        => FullName = fullName;
    public void ChangeAddress(Address address)
        => Address = address;
    public void ChangePesel(Pesel pesel)
        => Pesel = pesel;
}
