namespace MyClinic.Frontend.Features.Patients.DTOs;

public record PatientNameRequest(
    string FirstName,
    string? SecondName,
    string LastName
);