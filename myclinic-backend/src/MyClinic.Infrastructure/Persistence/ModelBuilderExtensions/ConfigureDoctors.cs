using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class DoctorsExtension
{
    public static ModelBuilder ConfigureDoctors(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Doctor>(doctor =>
        {
            doctor.ToTable("doctors");

            doctor.HasKey(d => d.Id);

            doctor.Property(d => d.Id)
                .HasConversion(id => id.Value, v => new DoctorId(v))
                .HasColumnName("id"); 

            doctor.OwnsOne(d => d.Title, title =>
            {
                title.Property(t => t.Title)
                    .HasMaxLength(30)
                    .HasColumnName("title");
            });

            doctor.OwnsOne(d => d.FullName, fullName =>
            {
                fullName.Property(fn => fn.First)
                    .HasMaxLength(100)
                    .HasColumnName("first_name");
                fullName.Property(fn => fn.Second)
                    .HasMaxLength(100)
                    .HasColumnName("second_name");
                fullName.Property(fn => fn.Last)
                    .HasMaxLength(100)
                    .HasColumnName("last_name");
            });

            doctor.OwnsOne(d => d.License, license =>
            {
                license.Property(l => l.Value)
                    .HasMaxLength(7)
                    .IsFixedLength()
                    .HasColumnName("license_number");
            });
        }
        );

        return modelBuilder;
    }
}
