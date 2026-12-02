namespace ShortUrl.Application.Services.Authentication;

public interface IAutheticationService
{
    AuthenticationResult Register(string firstName, string lastName, string email, string password);

    AuthenticationResult Login(string email, string password);
}
