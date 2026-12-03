using ErrorOr;
using ShortUrl.Application.Common.Interfaces.Authentication;
using ShortUrl.Application.Common.Interfaces.Persistence;
using ShortUrl.Domain.Common.Errors;
using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Services.Authentication;

public class AutheticationService(IJwtTokwnGenerator jwtTokenGenerator, IUserRepository userRepository) : IAutheticationService
{
    private readonly IJwtTokwnGenerator _jwtTokenGenerator = jwtTokenGenerator;

    private readonly IUserRepository _userRepository = userRepository;




    public ErrorOr<AuthenticationResult> Login(string email, string password)
    {
        //1. validate the user exists.
        if (_userRepository.GetUserByEmail(email) is not User user)
        {
            return Errors.Authentication.InvalidCredentials;

        }

        //2. validate the password is correct.
        if(user.Password != password)
        {
            return Errors.Authentication.InvalidCredentials;
        }

        //3. create jwt token.
        var token = _jwtTokenGenerator.GenerateToken(user);
        return new AuthenticationResult(
            user,
            token
        );
    }

    public ErrorOr<AuthenticationResult> Register(string firstName, string lastName, string email, string password)
    {
        //1. validate the user doesnt exist.

        if (_userRepository.GetUserByEmail(email) is not null)
        {
           return Errors.User.DuplicateEmail;
        }

        //2. create a user (generate a unique id and persist to the db)

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Password = password
        };
        _userRepository.Add(user);

        //3. create a jwt token

        var token = _jwtTokenGenerator.GenerateToken(user);
        return new AuthenticationResult(
            user,
            token
        );
    }
}
