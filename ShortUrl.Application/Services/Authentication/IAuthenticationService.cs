using ErrorOr;

namespace ShortUrl.Application.Services.Authentication;

public interface IAutheticationService
{
    ErrorOr<AuthenticationResult> Register(string firstName, string lastName, string email, string password);

    ErrorOr<AuthenticationResult> Login(string email, string password);
}
