using BeerCounter.Application.Auth;
using BeerCounter.Application.BeerEntries;
using BeerCounter.Application.Rankings;
using BeerCounter.Application.Rooms;
using BeerCounter.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace BeerCounter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBeerEntryService, BeerEntryService>();
        services.AddScoped<IRankingService, RankingService>();
        services.AddScoped<IRoomService, RoomService>();

        return services;
    }
}
