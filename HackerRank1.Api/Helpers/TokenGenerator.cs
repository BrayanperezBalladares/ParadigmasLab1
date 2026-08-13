using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HackerRank1.Api.DTOs;
using HackerRank1.Api.Entities;
using Microsoft.IdentityModel.Tokens;
namespace HackerRank1.Api.Helpers; public static class TokenGenerator { public static string GenerateToken(User user, JwtSettings settings) { var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email), new Claim(ClaimTypes.Role, user.Role) }; var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey)); return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(settings.Issuer, settings.Audience, claims, expires: DateTime.UtcNow.AddHours(1), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256))); } }