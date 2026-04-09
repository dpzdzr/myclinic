using ErrorOr;

namespace MyClinic.Domain.Common;

public sealed record class FullName
{
    public string First { get; } = null!;
    public string? Second { get; }
    public string Last { get; } = null!;

    private FullName() { }
    private FullName(string first, string last, string? second = null)
        => (First, Second, Last) = (first, second, last);

    public static ErrorOr<FullName> Create(string? first, string? last, string? second = null)
    {
        var errors = Validate(first, last);

        if (errors.Count > 0)
            return errors;

        return new FullName(first!.Trim(), last!.Trim(), Normalize(second));
    }

    private static List<Error> Validate(string? first, string? last)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(first))
            errors.Add(CommonErrors.FullName.FirstNameRequired);

        if (string.IsNullOrWhiteSpace(last))
            errors.Add(CommonErrors.FullName.LastNameRequired);

        return errors;
    }

    private static string? Normalize(string? s)
        => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}