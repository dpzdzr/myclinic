using ErrorOr;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Domain.Features.Specializations.Errors;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Domain.Features.Specializations.ValueObjects;
using MyClinic.Handlers.Abstractions;

namespace MyClinic.Handlers.Features.Specializations.Commands;

public sealed record class CreateSpecializationCommand(string? Name);

public sealed class CreateSpecializationHandler(
    ISpecializationRepository specs,
    IUnitOfWork uow
)
{
    private readonly ISpecializationRepository _specs = specs;
    private readonly IUnitOfWork _uow = uow;
    public async Task<ErrorOr<Guid>> HandleAsync(
        CreateSpecializationCommand cmd,
        CancellationToken ct
    )
    {
        var specNameResult = SpecializationName.Create(cmd.Name);
        if (specNameResult.IsError)
            return specNameResult.Errors;

        var spec = Specialization.Create(specNameResult.Value);

        await _specs.AddAsync(spec, ct);
        await _uow.SaveChangesAsync(ct);

        return spec.Id.Value;
    }
}