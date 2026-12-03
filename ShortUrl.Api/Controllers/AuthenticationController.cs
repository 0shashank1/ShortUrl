using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using ShortUrl.Application.Services.Authentication;
using ShortUrl.Contracts.Authentication;

namespace ShortUrl.Api.Controllers;

[Route("auth")]
public class AuthenticationController(IAutheticationService authenticationService) : ApiController
{
    private readonly IAutheticationService _authenticationService = authenticationService;


    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        if (request is null)
            return BadRequest();


        ErrorOr<AuthenticationResult> registerResult = _authenticationService.Register(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password
        );

        return registerResult.Match(
            authResult => Ok(MapAuthResult(authResult)),
            errors => Problem(errors)
        );

    }


    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        if (request is null)
            return BadRequest();

        var authResult = _authenticationService.Login(
            request.Email,
            request.Password
        );

        return authResult.Match(
            authResult => Ok(MapAuthResult(authResult)),
            errors => Problem(errors)
        );

    }




    private static AuthenticationResponse MapAuthResult(AuthenticationResult authResult)
    {
        var response = new AuthenticationResponse(
            authResult.User.Id,
            authResult.User.FirstName,
            authResult.User.LastName,
            authResult.User.Email,
            authResult.Token
        );
        return response;
    }



}
