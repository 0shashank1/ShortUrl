using ErrorOr;
using MediatR;
using ShortUrl.Application.Authentication.Common;

namespace ShortUrl.Application.Authentication.Queries.Login;

public record LoginQuery(
    string Email,
    string Password
): IRequest<ErrorOr<AuthenticationResult>>;
