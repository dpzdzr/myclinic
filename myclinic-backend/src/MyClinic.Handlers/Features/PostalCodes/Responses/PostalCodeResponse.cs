namespace MyClinic.Handlers.Features.PostalCodes.Responses;

public record PostalCodeResponse(
    Guid Id,
    string City,
    string Code
);