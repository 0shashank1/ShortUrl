using ErrorOr;
using MediatR;
using ShortUrl.Application.Authentication.Common;
using ShortUrl.Application.Common.Interfaces.Authentication;
using ShortUrl.Application.Common.Interfaces.Persistence;
using ShortUrl.Domain.Common.Errors;
using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Authentication.Queries.Login;


public class LoginQueryHandler(
    IJwtTokenGenerator jwtTokenGenerator,
    IUserRepository userRepository
) : IRequestHandler<LoginQuery, ErrorOr<AuthenticationResult>>
{

    private readonly IJwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
    private readonly IUserRepository _userRepository = userRepository;


    public async Task<ErrorOr<AuthenticationResult>> Handle(LoginQuery query, CancellationToken cancellationToken)
    {
        //1. validate the user exists.
        if (_userRepository.GetUserByEmail(query.Email) is not User user)
        {
            return Errors.Authentication.InvalidCredentials;

        }

        //2. validate the password is correct.
        if(user.Password != query.Password)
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
}
