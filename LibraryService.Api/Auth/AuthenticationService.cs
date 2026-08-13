using LibraryService.Api.DTOs;
namespace LibraryService.Api.Auth;

public interface IAuthenticationService { Task<UserDto?> AuthenticateAsync(string email, string password); }
public sealed class AuthenticationService : IAuthenticationService { public Task<UserDto?> AuthenticateAsync(string email, string password) => Task.FromResult(email == "admin" && password == "1234" ? new UserDto { Id = 1, Email = email, Password = password, Role = "admin" } : null); }