using ErrorOr;
using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Domain.Features.PostalCodes.Repositories;
using MyClinic.Domain.Features.PostalCodes.ValueObjects;
using MyClinic.Handlers.Abstractions;
using MyClinic.Handlers.Helpers;

namespace MyClinic.Handlers.Features.PostalCodes.Commands;

public record CreatePostalCodeCommand(string? City, string? Code);

public sealed class CreatePostalCodeHandler(IPostalCodeRepository repo, IUnitOfWork uow)
{
    private readonly IPostalCodeRepository _repo = repo;
    private readonly IUnitOfWork _uow = uow;

    public async Task<ErrorOr<Guid>> HandleAsync(CreatePostalCodeCommand command, CancellationToken ct)
    {
        var cityResult = City.Create(command.City);
        var codeResult = Code.Create(command.Code);

        var errors = ErrorOrHelpers.CombineErrors(cityResult, codeResult);

        if (errors.Count > 0)
            return errors;

        var postalCode = PostalCode.Create(cityResult.Value, codeResult.Value);
        await _repo.AddAsync(postalCode, ct);
        await _uow.SaveChangesAsync(ct);

        return postalCode.Id.Value;
    }
}