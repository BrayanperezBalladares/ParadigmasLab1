namespace HackerRank1.Features.Auth.Login;

public sealed record LoginRequest(int Id, string Email, string Password, string Role);