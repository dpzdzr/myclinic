using MyClinic.Api.EndpointsRegistration;
using MyClinic.Api.ServicesRegistration;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

builder.Services
    .AddCoreServices(builder.Configuration)
    .AddPatientServices()
    .AddPostalCodeServices()
    .AddDoctorServices()
    .AddSpecializationServices()
    .AddAvailabilityRuleServices()
    .AddAvailabilityExceptionServices()
    .AddAppointmentServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowBlazorClient");
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGroup("/api")
    .MapPatientsEndpoints()
    .MapPostalCodesEndpoints()
    .MapDoctorEndpoints()
    .MapSpecializationEndpoints()
    .MapAppointmentEndpoints();

app.Run();
