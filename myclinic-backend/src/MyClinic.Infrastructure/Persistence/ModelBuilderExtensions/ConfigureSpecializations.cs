using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Specializations.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class SpecializationsExtensions
{
    public static ModelBuilder ConfigureSpecializations(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Specialization>(specialization =>
        {
            specialization.ToTable("specializations");

            specialization.HasKey(s => s.Id);

            specialization.Property(s => s.Id)
                .HasConversion(id => id.Value, v => new SpecializationId(v))
                .HasColumnName("id");

            specialization.OwnsOne(s => s.Name, name =>
            {
                name.Property(n => n.Name)
                    .HasMaxLength(100)
                    .HasColumnName("name");
            });
        });

        return modelBuilder;
    }
}
