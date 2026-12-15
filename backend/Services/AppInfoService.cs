namespace backend.Services;

public class AppInfoService : IAppInfoService
{
    public string GetApplicationName()
    {
        return "Auditorium Booking API";
    }
}