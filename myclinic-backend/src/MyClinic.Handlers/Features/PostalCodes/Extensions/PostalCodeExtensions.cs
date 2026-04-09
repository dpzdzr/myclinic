using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Handlers.Features.PostalCodes.Responses;

namespace MyClinic.Handlers.Features.PostalCodes.Extensions;

public static class PostalCodeResponseExtensions
{
    public static PostalCodeResponse ToResponse(this PostalCode postalCode)
    {
        return new PostalCodeResponse(
            postalCode.Id.Value,
            postalCode.City.Value,
            postalCode.Code.Value
        );
    }
}