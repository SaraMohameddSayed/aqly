using Aqly.Application.Common.Interfaces;
using Aqly.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aqly.Infrastructure;

// Registers everything that does NOT depend on the DbContext (Identity store wiring
// lives in Persistence.DependencyInjection, since AddEntityFrameworkStores needs the context type).
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IDateTimeService, DateTimeService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
