using MyClinic.Domain.Common;
using MyClinic.Domain.Features.PostalCodes.ValueObjects;

namespace MyClinic.Domain.Features.PostalCodes.Entity;

public sealed class PostalCode : AuditableEntity
{
    public PostalCodeId Id { get; private set; } = null!;
    public City City { get; private set; } = null!;
    public Code Code { get; private set; } = null!;

    private PostalCode() { }
    private PostalCode(PostalCodeId id, City city, Code code)
        => (Id, City, Code) = (id, city, code);

    public static PostalCode Create(City city, Code code)
        => new(PostalCodeId.New(), city, code);

    public void ChangeCity(City city)
        => City = city;

    public void ChangeCode(Code code)
        => Code = code;
}