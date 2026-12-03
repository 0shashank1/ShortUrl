using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Authentication.Common;

public record AuthenticationResult
(
    User User,
    string Token
);
