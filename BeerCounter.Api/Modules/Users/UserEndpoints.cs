namespace BeerCounter.Api.Modules.Users;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users");

        group.MapGet("/", async (UserService userService) =>
        {
            return await userService.GetAllAsync();
        });

        return app;
    }
}