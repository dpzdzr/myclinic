using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Specializations.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class DoctorsSpecializationsExtensions
{
    public static ModelBuilder ConfigureDoctorsSpecializations(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DoctorSpecialization>(docSpec =>
        {
            docSpec.ToTable("doctors_specializations");

            docSpec.HasKey(ds => new { ds.DoctorId, ds.SpecializationId });

            docSpec.HasOne<Doctor>()
                .WithMany()
                .HasForeignKey(ds => ds.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            docSpec.HasOne<Specialization>()
                .WithMany()
                .HasForeignKey(ds => ds.SpecializationId)
                .OnDelete(DeleteBehavior.Cascade);

            docSpec.Property(ds => ds.DoctorId)
                .HasConversion(
                    id => id.Value,
                    v => new DoctorId(v))
                .HasColumnName("doctor_id");

            docSpec.Property(ds => ds.SpecializationId)
                .HasConversion(
                    id => id.Value,
                    v => new SpecializationId(v))
                .HasColumnName("specialization_id");
        });

        return modelBuilder;
    }
}
