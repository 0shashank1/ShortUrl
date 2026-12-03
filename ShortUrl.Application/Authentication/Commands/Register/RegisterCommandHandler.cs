using ErrorOr;
using MediatR;
using ShortUrl.Application.Authentication.Common;
using ShortUrl.Application.Common.Interfaces.Authentication;
using ShortUrl.Application.Common.Interfaces.Persistence;
using ShortUrl.Domain.Common.Errors;
using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Authentication.Commands.Register;


public class RegisterCommandHandler(
    IJwtTokenGenerator jwtTokenGenerator,
    IUserRepository userRepository
    ):  IRequestHandler<RegisterCommand, ErrorOr<AuthenticationResult>>
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<ErrorOr<AuthenticationResult>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        //1. validate the user doesnt exist.

        if (_userRepository.GetUserByEmail(command.Email) is not null)
        {
           return Errors.User.DuplicateEmail;
        }

        //2. create a user (generate a unique id and persist to the db)

        var user = new User
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            Email = command.Email,
            Password = command.Password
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
