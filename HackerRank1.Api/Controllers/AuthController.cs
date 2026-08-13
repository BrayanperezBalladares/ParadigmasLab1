using HackerRank1.Api.DTOs;
using HackerRank1.Api.Entities;
using HackerRank1.Api.Helpers;
using HackerRank1.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HackerRank1.Api.Controllers; public record TokenResponse(string token); [ApiController] public class AuthController(IAuthenticationService auth, JwtSettings settings) : ControllerBase { [HttpPost("/login")][AllowAnonymous] public async Task<IActionResult> Login(User user) { var valid = await auth.AuthenticateAsync(user.Email, user.Password); return valid is null ? Unauthorized() : Ok(new TokenResponse(TokenGenerator.GenerateToken(valid, settings))); } }