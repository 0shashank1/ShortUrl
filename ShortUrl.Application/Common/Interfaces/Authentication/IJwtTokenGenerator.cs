namespace ShortUrl.Application.Common.Interfaces.Authentication;

public interface IJwtTokwnGenerator
{
    string GenerateToken(Guid userId, string firstName, string lastName);
}
