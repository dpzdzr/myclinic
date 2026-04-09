using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.PostalCodes.DTOs;

namespace MyClinic.Frontend.Features.PostalCodes.Services;

public interface IPostalCodeApiClient
{
    Task<PagedResponse<PostalCodeResponse>> GetAsync(int page, int pageSize, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreatePostalCodeRequest request, CancellationToken ct = default);

}