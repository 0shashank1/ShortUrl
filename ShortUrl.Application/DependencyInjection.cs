using Microsoft.Extensions.DependencyInjection;
using ShortUrl.Application.Services.Authentication;

namespace ShortUrl.Application;

public static class DependencyInjection
{

    public static IServiceCollection AddApplication(this IServiceCollection services){
        services.AddScoped<IAutheticationService, AutheticationService>();


        return services;
    }
}
