using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Common.Interfaces.Authentication;

public interface IJwtTokwnGenerator
{
    string GenerateToken(User user);
}
