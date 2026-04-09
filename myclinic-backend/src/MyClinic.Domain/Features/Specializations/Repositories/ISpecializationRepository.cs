using MyClinic.Domain.Features.Specializations.Entity;

namespace MyClinic.Domain.Features.Specializations.Repositories;

public interface ISpecializationRepository
{
    Task<(IReadOnlyList<Specialization> Specializations, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken ct = default);
    Task<Specialization?> GetByIdAsync(
        SpecializationId id,
        CancellationToken ct = default);
    Task<IReadOnlyList<Specialization>> GetByIdsAsync(
        IEnumerable<SpecializationId> ids,
        CancellationToken ct = default);
    Task AddAsync(
        Specialization specialization,
        CancellationToken ct = default);
    Task<bool> ExistsByIdAsync(
        SpecializationId id,
        CancellationToken ct = default);
}