using ErrorOr;
using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Domain.Features.PostalCodes.Errors;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Handlers.Features.PostalCodes.Extensions;
using MyClinic.Handlers.Features.PostalCodes.Responses;

namespace MyClinic.Handlers.Features.PostalCodes.Queries;

public record class GetPostalCodeByIdQuery(Guid Id);

public sealed class GetPostalCodeByIdHandler(IPostalCodeRepository repo)
{
    private readonly IPostalCodeRepository _repo = repo;

    public async Task<ErrorOr<PostalCodeResponse>> HandleAsync(
        GetPostalCodeByIdQuery query,
        CancellationToken ct
    )
    {
        var postalCodeIdResult = PostalCodeId.FromGuid(query.Id);
        if (postalCodeIdResult.IsError)
            return postalCodeIdResult.Errors;

        var postalCode = await _repo.GetByIdAsync(postalCodeIdResult.Value, ct);

        return postalCode is not null
            ? postalCode.ToResponse()
            : PostalCodeErrors.PostalCode.NotFound;
    }
}