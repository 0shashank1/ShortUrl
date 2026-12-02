using ShortUrl.Application.Common.Interfaces.Services;

namespace ShortUrl.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
