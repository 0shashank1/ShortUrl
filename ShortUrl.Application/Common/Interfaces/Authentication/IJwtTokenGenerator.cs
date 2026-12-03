using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Common.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
