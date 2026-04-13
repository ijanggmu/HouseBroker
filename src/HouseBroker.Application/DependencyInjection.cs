using FluentValidation;
using HouseBroker.Application.Commissions;
using HouseBroker.Application.Listings;
using Microsoft.Extensions.DependencyInjection;

namespace HouseBroker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining(typeof(Listings.Validators.CreateListingRequestValidator));
        services.AddScoped<ICommissionEngine, CommissionEngine>();
        services.AddScoped<IListingService, ListingService>();
        return services;
    }
}
