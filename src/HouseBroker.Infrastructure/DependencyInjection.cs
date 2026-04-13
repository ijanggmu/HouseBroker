using HouseBroker.Application.Abstractions.Caching;
using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Application.Abstractions.Security;
using HouseBroker.Application.Abstractions.Users;
using HouseBroker.Application.Auth;
using HouseBroker.Infrastructure.Caching;
using HouseBroker.Infrastructure.Identity;
using HouseBroker.Infrastructure.Persistence;
using HouseBroker.Infrastructure.Repositories;
using HouseBroker.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HouseBroker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddMemoryCache();
        services.AddSingleton<IListingCache, MemoryListingCache>();
        services.AddScoped<IPropertyListingRepository, PropertyListingRepository>();
        services.AddScoped<ICommissionRateRuleRepository, CommissionRateRuleRepository>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IBrokerProfileProvider, BrokerProfileProvider>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
