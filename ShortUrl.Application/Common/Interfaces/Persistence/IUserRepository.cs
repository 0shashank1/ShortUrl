using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Common.Interfaces.Persistence;

public interface IUserRepository
{
    User? GetUserByEmail(string email);

    void Add(User user);
}
