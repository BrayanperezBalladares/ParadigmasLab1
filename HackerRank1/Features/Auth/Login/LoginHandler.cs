namespace HackerRank1.Features.Auth.Login;

public sealed class LoginHandler
{
    public Task<AuthenticatedUser?> HandleAsync(LoginRequest request)
    {
        if (request.Email == "admin" && request.Password == "1234")
        {
            return Task.FromResult<AuthenticatedUser?>(
                new AuthenticatedUser(1, request.Email, "admin"));
        }

        return Task.FromResult<AuthenticatedUser?>(null);
    }
}