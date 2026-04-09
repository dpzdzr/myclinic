using ErrorOr;
using MyClinic.Domain.Features.Availabilities.Repositories;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Handlers.Common;
using MyClinic.Handlers.Features.AvailabilityExceptions.Extensions;
using MyClinic.Handlers.Features.AvailabilityExceptions.Responses;

namespace MyClinic.Handlers.Features.AvailabilityExceptions.Queries;

public sealed record GetAvailabilityExceptionsQuery(
    DoctorId DoctorId,
    int Page,
    int PageSize,
    DateOnly? FromDate,
    DateOnly? ToDate,
    DayOfWeek? Day,
    bool? Desc
);

public sealed class GetAvailabilityExceptionsHandler(
    IDoctorRepository doctors,
    IAvailabilityExceptionRepository exceptions
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly IAvailabilityExceptionRepository _exceptions = exceptions;

    public async Task<ErrorOr<PagedResult<AvailabilityExceptionResponse>>> HandleAsync(
        GetAvailabilityExceptionsQuery query,
        CancellationToken ct = default
    )
    {
        if (!await _doctors.ExistsByIdAsync(query.DoctorId, ct))
            return DoctorErrors.Doctor.NotFoundById;

        var (exceptions, totalCount) = await _exceptions.GetPagedByDoctorIdAsync(
            query.Page,
            query.PageSize,
            query.DoctorId,
            query.FromDate,
            query.ToDate,
            query.Day,
            query.Desc,
            ct
        );

        var items = exceptions
            .Select(e => e.ToResponse())
            .ToList();

        return new PagedResult<AvailabilityExceptionResponse>(
            items,
            query.Page,
            query.PageSize,
            totalCount);
    }
}