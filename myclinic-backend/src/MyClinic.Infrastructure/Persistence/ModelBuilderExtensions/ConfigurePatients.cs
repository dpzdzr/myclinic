using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.PostalCodes.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class PatientsExtennsion
{
    public static ModelBuilder ConfigurePatients(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(patient =>
        {
            patient.ToTable("patients");

            patient.HasKey(p => p.Id);

            patient.Property(p => p.Id)
                .HasConversion(id => id.Value, v => new PatientId(v))
                .HasColumnName("id");

            patient.OwnsOne(p => p.FullName, fullName =>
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

            patient.OwnsOne(p => p.Pesel, pesel =>
            {
                pesel.Property(p => p.Value)
                    .HasMaxLength(11)
                    .IsFixedLength()
                    .HasColumnName("pesel");
                pesel.HasIndex(x => x.Value).IsUnique();
            });

            patient.OwnsOne(p => p.Address, address =>
            {
                address.Property(a => a.Street)
                    .HasMaxLength(100)
                    .HasColumnName("street");
                address.Property(a => a.HouseNumber)
                    .HasMaxLength(100)
                    .HasColumnName("house_number");
                address.Property(a => a.ApartmentNumber)
                    .HasMaxLength(100)
                    .HasColumnName("apartment_number");
                address.Property(a => a.PostalCodeId)
                    .HasConversion(x => x.Value, v => new PostalCodeId(v))
                    .HasColumnName("postal_code_id");

                address.HasOne<PostalCode>()
                    .WithMany()
                    .HasForeignKey("PostalCodeId")
                    .OnDelete(DeleteBehavior.Restrict);
            });
        });

        return modelBuilder;
    }
}
