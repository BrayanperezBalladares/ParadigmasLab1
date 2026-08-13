using LibraryService.Api.Auth;
using LibraryService.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LibraryService.Api.Controllers;

[ApiController]
public class AuthController(IAuthenticationService authentication, JwtSettings settings) : ControllerBase
{
    [HttpPost("/login")][AllowAnonymous] public async Task<IActionResult> Login(UserDto user) { var valid = await authentication.AuthenticateAsync(user.Email, user.Password); return valid is null ? Unauthorized() : Ok(new TokenResponse(TokenGenerator.GenerateToken(valid, settings))); }
}