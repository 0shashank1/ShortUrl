using Microsoft.Extensions.Configuration;

using Microsoft.Extensions.DependencyInjection;
using ShortUrl.Application.Common.Interfaces.Authentication;
using ShortUrl.Application.Common.Interfaces.Persistence;
using ShortUrl.Application.Common.Interfaces.Services;
using ShortUrl.Infrastructure.Authentication;
using ShortUrl.Infrastructure.Persistence;
using ShortUrl.Infrastructure.Services;

namespace ShortUrl.Infrastructure;

public static class DependencyInjection
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        ConfigurationManager configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddSingleton<IJwtTokwnGenerator, JwtTokenGenerator>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddScoped<IUserRepository, UserRepository>();


        return services;
    }
}
