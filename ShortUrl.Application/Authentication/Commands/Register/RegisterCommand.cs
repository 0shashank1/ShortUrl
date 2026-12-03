using ErrorOr;
using MediatR;
using ShortUrl.Application.Authentication.Common;

namespace ShortUrl.Application.Authentication.Commands.Register;

public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password
): IRequest<ErrorOr<AuthenticationResult>>;
