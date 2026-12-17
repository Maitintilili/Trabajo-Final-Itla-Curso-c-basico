using Microsoft.Extensions.Configuration;

namespace ProyectoFinalCsBasico.Application.Services;

public sealed class BusinessClock
{
    private readonly TimeZoneInfo _timeZone;

    public BusinessClock(IConfiguration configuration)
    {
        var timeZoneId = configuration["Business:TimeZone"] ?? "America/Santo_Domingo";
        try
        {
            _timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            throw new InvalidOperationException($"La zona horaria configurada no existe: {timeZoneId}.");
        }
    }

    public DateTime Now => TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, _timeZone).DateTime;

    public DateTime Today => Now.Date;
}
