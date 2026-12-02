using ShortUrl.Application.Common.Interfaces.Authentication;

namespace ShortUrl.Application.Services.Authentication;

public class AutheticationService(IJwtTokwnGenerator jwtTokenGenerator) : IAutheticationService
{
    private readonly IJwtTokwnGenerator _jwtTokenGenerator = jwtTokenGenerator;



    public AuthenticationResult Login(string email, string password)
    {
        return new AuthenticationResult(
            Guid.NewGuid(),
            "sha",
            "kam",
            email,
            "token"
        );
    }

    public AuthenticationResult Register(string firstName, string lastName, string email, string password)
    {
        //check if user already exists
        // create a user
        // create a JWT token

        Guid userId = Guid.NewGuid();
        var token = _jwtTokenGenerator.GenerateToken(userId, firstName, lastName);
        return new AuthenticationResult(
            Guid.NewGuid(),
            firstName,
            lastName,
            email,
            token
        );
    }
}
