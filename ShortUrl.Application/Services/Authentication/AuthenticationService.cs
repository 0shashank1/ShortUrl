using ShortUrl.Application.Common.Interfaces.Authentication;
using ShortUrl.Application.Common.Interfaces.Persistence;
using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Services.Authentication;

public class AutheticationService(IJwtTokwnGenerator jwtTokenGenerator, IUserRepository userRepository) : IAutheticationService
{
    private readonly IJwtTokwnGenerator _jwtTokenGenerator = jwtTokenGenerator;

    private readonly IUserRepository _userRepository = userRepository;




    public AuthenticationResult Login(string email, string password)
    {
        //1. validate the user exists.
        if (_userRepository.GetUserByEmail(email) is not User user)
        {
            throw new Exception("user with given mail doesnt exist.");
        }

        //2. validate the password is correct.
        if(user.Password != password)
        {
            throw new Exception("invalid password");
        }

        //3. create jwt token.
        var token = _jwtTokenGenerator.GenerateToken(user);
        return new AuthenticationResult(
            user,
            token
        );
    }

    public AuthenticationResult Register(string firstName, string lastName, string email, string password)
    {
        //1. validate the user doesnt exist.

        if (_userRepository.GetUserByEmail(email) is not null)
        {
            throw new Exception("user exists, please login");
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
