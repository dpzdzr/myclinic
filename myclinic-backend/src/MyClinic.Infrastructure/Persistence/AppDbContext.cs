using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.Appointments.Entity;
using MyClinic.Domain.Features.Availabilities.Entity;
using MyClinic.Domain.Features.Doctors.Entity;
using MyClinic.Domain.Features.Patients.Entity;
using MyClinic.Domain.Features.PostalCodes.Entity;
using MyClinic.Domain.Features.Specializations.Entity;
using MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

namespace MyClinic.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<PostalCode> PostalCodes { get; set; }
    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<DoctorSpecialization> DoctorsSpecializations { get; set; }
    public DbSet<AvailabilityRule> AvailabilityRules { get; set; }
    public DbSet<AvailabilityException> AvailabilityExceptions { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ConfigurePatients()
            .ConfigureDoctors()
            .ConfigurePostalCodes()
            .ConfigureSpecializations()
            .ConfigureDoctorsSpecializations()
            .ConfigureAvailabilityRules()
            .ConfigureAvailabilityExceptions()
            .ConfigureAppointments();

        modelBuilder
            .ConfigureAuditableEntities();
    }
}
