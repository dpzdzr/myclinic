using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.Specializations.DTOs;

namespace MyClinic.Frontend.Features.Specializations.Services;

public interface ISpecializationApiClient
{
        Task<PagedResponse<SpecializationResponse>> GetAsync(
            int page,
            int pageSize,
            CancellationToken ct = default
        );

        Task<Guid> CreateAsync(
                CreateSpecializationRequest request,
                CancellationToken ct = default
        );
}