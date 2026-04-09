using Microsoft.EntityFrameworkCore;
using MyClinic.Domain.Features.PostalCodes.Entity;

namespace MyClinic.Infrastructure.Persistence.ModelBuilderExtensions;

public static class PostalCodeExtension
{
    public static ModelBuilder ConfigurePostalCodes(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PostalCode>(postalCode =>
        {
            postalCode.ToTable("postal_codes");

            postalCode.HasKey(pc => pc.Id);

            postalCode.Property(pc => pc.Id)
                .HasConversion(id => id.Value, v => new PostalCodeId(v))
                .HasColumnName("id");

            postalCode.OwnsOne(pc => pc.City, city =>
            {
                city.Property(c => c.Value).HasColumnName("city");
            });

            postalCode.OwnsOne(pc => pc.Code, code =>
            {
                code.Property(c => c.Value).HasColumnName("code");
            });
        });

        return modelBuilder;
    }
}
