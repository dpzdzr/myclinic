using MyClinic.Handlers.Abstractions;
using MyClinic.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MyClinic.Infrastructure.Persistence.Helpers;

namespace MyClinic.Api.ServicesRegistration;

public static class CoreServiceCollection
{
    public static IServiceCollection AddCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connString = configuration.GetConnectionString("Default");
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<AuditSaveChangesInterceptor>();
            options
                .UseNpgsql(connString)
                .AddInterceptors(interceptor);
        });

        services.AddCors(options =>
        {
            options.AddPolicy("AllowBlazorClient", policy =>
            {
                policy
                    .WithOrigins("http://localhost:5062")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<AuditSaveChangesInterceptor>();

        return services;
    }
}
