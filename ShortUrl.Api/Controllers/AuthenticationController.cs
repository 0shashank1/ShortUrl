using ShortUrl.Contracts.Authentication;
using Microsoft.AspNetCore.Mvc;
using ShortUrl.Application.Services.Authentication;

namespace ShortUrl.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthenticationController(IAutheticationService authenticationService) : ControllerBase
{
    private readonly IAutheticationService _authenticationService = authenticationService;


    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        if (request is null)
            return BadRequest();


        var authResult = _authenticationService.Register(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password
        );

        var response = new AuthenticationResponse(
            authResult.User.Id,
            authResult.User.FirstName,
            authResult.User.LastName,
            authResult.User.Email,
            authResult.Token
        );

        return Ok(response);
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

        var response = new AuthenticationResponse(
            authResult.User.Id,
            authResult.User.FirstName,
            authResult.User.LastName,
            authResult.User.Email,
            authResult.Token
        );

        return Ok(response);
    }



}
