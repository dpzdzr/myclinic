using MyClinic.Frontend.Features.Availability.DTOs;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;

namespace MyClinic.Frontend.Features.Availability.Services;

public interface IAvailabilityExceptionApiClient
{
    Task<PagedResponse<AvailabilityExceptionDto>> GetExceptionsAsync(
        Guid doctorId, 
        int page, 
        int pageSize, 
        DateOnly? fromDate, 
        DateOnly? toDate, 
        DayOfWeek? day,
        bool? desc,
        CancellationToken ct = default     
    );

    Task<Guid> CreateExceptionAsync(
        Guid doctorId,
        AvailabilityExceptionCreateDto dto,
        CancellationToken ct = default
    );
}