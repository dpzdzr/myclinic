using ErrorOr;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Doctors.Errors;
using MyClinic.Domain.Features.Doctors.Repositories;
using MyClinic.Domain.Features.Specializations.Repositories;
using MyClinic.Handlers.Features.Doctors.Extensions;
using MyClinic.Handlers.Features.Doctors.Responses;
using MyClinic.Handlers.Features.Specializations.Responses;

namespace MyClinic.Handlers.Features.Doctors.Queries;

public sealed record class GetDoctorByIdQuery(DoctorId Id);

public sealed class GetDoctorByIdHandler(
    IDoctorRepository doctors,
    ISpecializationRepository specs,
    IDoctorSpecializationRepository docSpecs
)
{
    private readonly IDoctorRepository _doctors = doctors;
    private readonly ISpecializationRepository _specs = specs;
    private readonly IDoctorSpecializationRepository _docSpecs = docSpecs;

    public async Task<ErrorOr<DoctorResponse>> HandleAsync(
        GetDoctorByIdQuery query,
        CancellationToken ct
    )
    {
        var doctor = await _doctors.GetDoctorById(query.Id, ct);
        if (doctor is null)
            return DoctorErrors.Doctor.NotFoundById;

        var specIds = await _docSpecs.GetSpecializationsIdsByDoctorId(query.Id, ct);
        if (specIds.Count == 0)
            return doctor.ToResponse([]);

        var specs = await _specs.GetByIdsAsync(specIds, ct);
        var specsResponses = specs.Select(s => SpecializationResponse.FromDomain(s)).ToList();

        return doctor.ToResponse(specsResponses); 
    }
}