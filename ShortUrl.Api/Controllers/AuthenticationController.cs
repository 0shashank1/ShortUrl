using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using ShortUrl.Contracts.Authentication;
using MediatR;
using ShortUrl.Application.Authentication.Commands.Register;
using ShortUrl.Application.Authentication.Common;
using ShortUrl.Application.Authentication.Queries.Login;


namespace ShortUrl.Api.Controllers;

[Route("auth")]
public class AuthenticationController(ISender mediator) : ApiController
{

    private readonly ISender _mediator = mediator;


    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (request is null)
            return BadRequest();

        var command = new RegisterCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password
        );

        ErrorOr<AuthenticationResult> registerResult = await _mediator.Send(command);

        return registerResult.Match(
            authResult => Ok(MapAuthResult(authResult)),
            errors => Problem(errors)
        );

    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (request is null)
            return BadRequest();

        var query = new LoginQuery(
            request.Email,
            request.Password
        );
        var authResult = await _mediator.Send(query);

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
