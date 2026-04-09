using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

internal static class AppointmentExtension
{
    internal static ModelBuilder ConfigureAppointments(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(appointment =>
        {
            appointment.ToTable("appointments");

            appointment.HasKey(a => a.Id);

            appointment.Property(a => a.Id)
                .HasConversion(
                    id => id.Value,
                    v => new AppointmentId(v)
                )
                .HasColumnName("id");

            appointment.Property(a => a.DoctorId)
                .HasConversion(
                    id => id.Value,
                    v => new DoctorId(v)
                )
                .HasColumnName("doctor_id");

            appointment.Property(a => a.PatientId)
                .HasConversion(
                    id => id.Value,
                    v => new PatientId(v)
                )
                .HasColumnName("patient_id");

            appointment.HasOne<Doctor>()
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            appointment.HasOne<Patient>()
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            appointment.OwnsOne(a => a.DateTimeRange, dateTimeRange =>
            {
                dateTimeRange.Property(dtr => dtr.Start)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("start_date_time");

                dateTimeRange.Property(dtr => dtr.End)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("end_date_time");
            });

            appointment.OwnsOne(a => a.Prescription, prescription =>
            {
                prescription.Property(p => p.Text)
                    .HasColumnName("prescription");
            });

            appointment.OwnsOne(a => a.Status, status =>
            {
                status.Property(s => s.Value)
                    .HasColumnName("status");
            });
        });

        return modelBuilder;
    }
}
