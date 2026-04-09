namespace MyClinic.Frontend.Features.Appointments.Helpers;

public enum AppointmentStatus
{
    Scheduled,
    Completed,
    Cancelled,
    NoShow
}

internal class AppointmentStatusMapper
{
    private static readonly Dictionary<AppointmentStatus, string> ToDisplay = new()
    {
        [AppointmentStatus.Scheduled] = "Zaplanowana",
        [AppointmentStatus.Completed] = "Zakończona",
        [AppointmentStatus.Cancelled] = "Anulowana",
        [AppointmentStatus.NoShow] = "Nieobecność"
    };

    private static readonly Dictionary<string, AppointmentStatus> FromApi = new()
    {
        ["Scheduled"] = AppointmentStatus.Scheduled,
        ["Completed"] = AppointmentStatus.Completed,
        ["Cancelled"] = AppointmentStatus.Cancelled,
        ["NoShow"] = AppointmentStatus.NoShow
    };
    
    public static string ToPolish(AppointmentStatus status)
        => ToDisplay[status];

    public static AppointmentStatus FromApiString(string status)
        => FromApi.GetValueOrDefault(status, AppointmentStatus.Scheduled);

    public static string ToApiString(AppointmentStatus status)
        => status.ToString();
}