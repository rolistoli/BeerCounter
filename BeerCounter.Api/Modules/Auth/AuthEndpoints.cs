using BeerCounter.Lib.Users;

namespace BeerCounter.Api.Modules.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/register", async (
            CreateUserRequest request,
            AuthService authService) =>
        {
            return await authService.RegisterAsync(request);
        });

        group.MapPost("/login", async (
            LoginRequest request,
            AuthService authService) =>
        {
            return await authService.LoginAsync(request);
        });

        return app;
    }
}