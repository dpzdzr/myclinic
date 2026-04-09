using MyClinic.Domain.Features.PostalCodes.Entity;

namespace MyClinic.Domain.Features.PostalCodes.Repositories;

public interface IPostalCodeRepository
{
    Task<bool> ExistsAsync(PostalCodeId id, CancellationToken ct = default);
    Task AddAsync(PostalCode postalCode, CancellationToken ct = default);
    Task<PostalCode?> GetByIdAsync(PostalCodeId id, CancellationToken ct = default);
    Task<IReadOnlyList<PostalCode>> GetByIdsAsync(IEnumerable<PostalCodeId> ids, CancellationToken ct = default);
    Task<(IReadOnlyList<PostalCode> PostalCodes, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search, string? sortBy, bool? desc, CancellationToken ct = default);
}