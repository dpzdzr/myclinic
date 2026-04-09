using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;


public static class AvailabilityExceptionExtension
{
    public static ModelBuilder ConfigureAvailabilityExceptions(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AvailabilityException>(exception =>
        {
            exception.ToTable("availability_exceptions");

            exception.HasKey(e => e.Id);

            exception.Property(e => e.Id)
                .HasConversion(
                    id => id.Value,
                    v => new AvailabilityExceptionId(v))
                .HasColumnName("id");

            exception.Property(e => e.DoctorId)
                .HasConversion(
                    id => id.Value,
                    v => new DoctorId(v))
                .HasColumnName("doctor_id");

            exception.HasOne<Doctor>()
                .WithMany()
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            exception.OwnsOne(e => e.DayOfWeek, dayOfWeek =>
            {
                dayOfWeek.Property(d => d.Day).HasColumnName("day_of_week");
            });

            exception.OwnsOne(e => e.DateRange, dateRange =>
            {
                dateRange.Property(dr => dr.Start).HasColumnName("date_start");
                dateRange.Property(dr => dr.End).HasColumnName("date_end");
            });

            exception.OwnsOne(e => e.TimeRange, timeRange =>
            {
                timeRange.Property(tr => tr.Start).HasColumnName("time_start");
                timeRange.Property(tr => tr.End).HasColumnName("time_end");
            });
        });

        return modelBuilder;
    }
}