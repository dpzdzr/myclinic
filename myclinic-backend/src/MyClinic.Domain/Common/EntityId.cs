using ErrorOr;

namespace MyClinic.Domain.Common;

public abstract record class EntityId<T>(Guid Value)
{
    protected static ErrorOr<T> Create(Guid value, Func<Guid, T> factory)
    {
        var validation = Validate(value);

        if (validation.IsError)
            return validation.Errors;

        return factory(validation.Value);
    }

    protected static ErrorOr<T> Create(Guid? value, Func<Guid, T> factory)
    {
        if (value is null)
            return CommonErrors.EntityId.GuidRequired;

        return Create(value.Value, factory);
    }

    protected static ErrorOr<Guid> Validate(Guid value)
    {
        if (value == Guid.Empty)
            return CommonErrors.EntityId.GuidRequired;

        return value;
    }
}