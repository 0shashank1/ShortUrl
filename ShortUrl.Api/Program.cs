using Microsoft.AspNetCore.Mvc.Infrastructure;
using ShortUrl.Api.Common.Errors;
using ShortUrl.Api.Filters;
using ShortUrl.Api.Middleware;
using ShortUrl.Application;
using ShortUrl.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    // error handling through filters.
    // builder.Services.AddControllers(options => options.Filters.Add<ErrorHandlingFilterAttrbute>());

    builder.Services.AddControllers();

    builder.Services.AddSingleton<ProblemDetailsFactory, ShortUrlProblemDetailsFactory>();

}
var app = builder.Build();
{
    // errorhandling through middleware.
    // app.UseMiddleware<ErrorHandlingMiddleware>();


    app.UseExceptionHandler("/Error");
    app.UseHttpsRedirection();
    app.MapControllers();
    app.Run();
}
