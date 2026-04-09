using ErrorOr;
using MyClinic.Domain.Features.Doctors.Errors;

namespace MyClinic.Domain.Features.Doctors.ValueObjects;

public sealed record class DoctorTitle
{
    public string Title { get; private set; } = null!;

    public DoctorTitle(){}
    public DoctorTitle(string title)
        => Title = title;
    
    public static ErrorOr<DoctorTitle> Create(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return DoctorErrors.DoctorTitle.TitleRequired;

        return new DoctorTitle(title);
    }
}