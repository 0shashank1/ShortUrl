using ShortUrl.Domain.Entities;

namespace ShortUrl.Application.Services.Authentication;

public record AuthenticationResult
(
    User User,
    string Token
);
