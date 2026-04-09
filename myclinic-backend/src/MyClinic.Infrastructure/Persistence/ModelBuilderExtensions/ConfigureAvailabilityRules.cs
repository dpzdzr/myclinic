using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class AvailabilityRulesExtensions
{
    public static ModelBuilder ConfigureAvailabilityRules(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AvailabilityRule>(availabilityRule =>
        {
            availabilityRule.ToTable("availability_rules");

            availabilityRule.HasKey(ar => ar.Id);

            availabilityRule.Property(ar => ar.Id)
                .HasConversion(
                    id => id.Value,
                    v => new AvailabilityRuleId(v))
                .HasColumnName("id");

            availabilityRule.Property(ar => ar.DoctorId)
                .HasConversion(
                    doctorId => doctorId.Value,
                    v => new DoctorId(v))
                .HasColumnName("doctor_id");

            availabilityRule.HasOne<Doctor>()
                .WithMany()
                .HasForeignKey(ar => ar.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            availabilityRule.OwnsOne(ar => ar.SlotMinutes, slotMinutes =>
            {
                slotMinutes.Property(sm => sm.Value).HasColumnName("slot_minutes");
            });

            availabilityRule.OwnsOne(ar => ar.DayOfWeek, dayOfWeek =>
            {
                dayOfWeek.Property(dow => dow.Day).HasColumnName("day_of_week");
            });

            availabilityRule.OwnsOne(ar => ar.DateRange, dateRange =>
            {
                dateRange.Property(dr => dr.Start).HasColumnName("date_start");
                dateRange.Property(dr => dr.End).HasColumnName("date_end");
            });

            availabilityRule.OwnsOne(ar => ar.TimeRange, timeRange =>
            {
                timeRange.Property(tr => tr.Start).HasColumnName("time_start");
                timeRange.Property(tr => tr.End).HasColumnName("time_end");
            });
        });

        return modelBuilder;
    }
}