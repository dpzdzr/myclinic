using MyClinic.Frontend.Features.Appointments.DTOs;
using MyClinic.Frontend.Features.Common;
using MyClinic.Frontend.Features.Common.Pagination;
using MyClinic.Frontend.Features.Doctors.DTOs;

namespace MyClinic.Frontend.Features.Doctors.Services;

public interface IDoctorApiClient
{
   Task<PagedResponse<DoctorResponse>> GetDoctorsAsync(
      int page,
      int  pageSize,
      string? search,
      CancellationToken cancellationToken = default
   );

   Task<DoctorResponse?> GetDoctorByIdAsync(
      Guid doctorId,
      CancellationToken ct = default
   );

   Task<Guid> CreateDoctorAsync(
      CreateDoctorRequest req,
      CancellationToken ct = default
   );

   Task AddSpecializationAsync(
      Guid doctorId,
      AddSpecializationRequest req,
      CancellationToken ct = default
   );

   Task RemoveSpecializationAsync(
      Guid doctorId,
      Guid specializationId,
      CancellationToken ct = default
   );

   Task<IReadOnlyList<SlotResponse>> GetSlotsForDateAsync(
      Guid doctorId,
      DateOnly date,
      CancellationToken ct = default
   );
}