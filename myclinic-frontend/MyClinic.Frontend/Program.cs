using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyClinic.Frontend;
using MyClinic.Frontend.Features.Appointments.Services;
using MyClinic.Frontend.Features.Availability.Services;
using MyClinic.Frontend.Features.Doctors.Services;
using MyClinic.Frontend.Features.Patients.Services;
using MyClinic.Frontend.Features.PostalCodes.Services;
using MyClinic.Frontend.Features.Specializations.Services;
using Radzen;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddJsonFile($"appsettings.{builder.HostEnvironment.Environment}.json", optional: true);

var apiBase = builder.Configuration["Api:BaseUrl"]!;

var absoluteApiBase = new Uri(new Uri(builder.HostEnvironment.BaseAddress), apiBase.TrimStart('/') + "/");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = absoluteApiBase });

builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

builder.Services.AddScoped<IPatientApiClient, PatientApiClient>();
builder.Services.AddScoped<IPostalCodeApiClient, PostalCodeApiClient>();
builder.Services.AddScoped<ISpecializationApiClient, SpecializationApiClient>();
builder.Services.AddScoped<IDoctorApiClient, DoctorApiClient>();
builder.Services.AddScoped<IAvailabilityRuleApiClient, AvailabilityRuleApiClient>();
builder.Services.AddScoped<IAvailabilityExceptionApiClient, AvailabilityExceptionApiClient>();
builder.Services.AddScoped<IAppointmentApiClient, AppointmentApiClient>();

await builder.Build().RunAsync();
