using HackerRank1.Common.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Features.Auth.Login;

[ApiController]
public sealed class LoginController : ControllerBase
{
    private readonly LoginHandler _handler;
    private readonly JwtSettings _jwtSettings;

    public LoginController(LoginHandler handler, JwtSettings jwtSettings)
    {
        _handler = handler;
        _jwtSettings = jwtSettings;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _handler.HandleAsync(request);
        return user is null
            ? Unauthorized()
            : Ok(new LoginResponse(TokenGenerator.GenerateToken(user, _jwtSettings)));
    }
}