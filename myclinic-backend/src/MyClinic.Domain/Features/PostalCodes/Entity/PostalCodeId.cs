using ErrorOr;
using MyClinic.Domain.Common;

namespace MyClinic.Domain.Features.PostalCodes.Entity;

public sealed record class PostalCodeId(Guid Value) : EntityId<PostalCodeId>(Value)
{
    public static ErrorOr<PostalCodeId> FromGuid(Guid value)
        => Create(value, g => new PostalCodeId(g));

    public static ErrorOr<PostalCodeId> FromGuid(Guid? value)
        => Create(value, g => new PostalCodeId(g));

    public static PostalCodeId New()
        => new(Guid.NewGuid());
}