using KTUPlatform.Application.Common.Interfaces;

namespace KTUPlatform.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.UtcNow;
}
