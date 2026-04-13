using HouseBroker.Domain.Common;
using HouseBroker.Domain.Entities;
using HouseBroker.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HouseBroker.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<AppDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var environment = provider.GetRequiredService<IWebHostEnvironment>();

        await context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        await EnsureRolesAsync(roleManager, cancellationToken).ConfigureAwait(false);
        await EnsureCommissionRulesAsync(context, cancellationToken).ConfigureAwait(false);

        if (environment.IsDevelopment())
        {
            await EnsureDemoUsersAsync(userManager, cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task EnsureRolesAsync(RoleManager<IdentityRole> roleManager, CancellationToken cancellationToken)
    {
        foreach (var role in new[] { ApplicationRoles.HouseSeeker, ApplicationRoles.Broker })
        {
            if (!await roleManager.RoleExistsAsync(role).ConfigureAwait(false))
            {
                await roleManager.CreateAsync(new IdentityRole(role)).ConfigureAwait(false);
            }
        }
    }

    private static async Task EnsureCommissionRulesAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var utc = DateTimeOffset.UtcNow;
        var existing = await context.CommissionRateRules.ToListAsync(cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
        {
            var changed = false;
            foreach (var rule in existing)
            {
                if (rule.Version <= 0)
                {
                    rule.Version = 1;
                    changed = true;
                }

                if (!rule.IsActive)
                {
                    rule.IsActive = true;
                    changed = true;
                }

                if (rule.EffectiveFromUtc == default)
                {
                    rule.EffectiveFromUtc = utc;
                    changed = true;
                }
            }

            if (changed)
            {
                await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            return;
        }

        context.CommissionRateRules.AddRange(
            new CommissionRateRule
            {
                SlabKey = CommissionSlabKeys.BelowFiftyLakh,
                RatePercent = 2.0m,
                Version = 1,
                EffectiveFromUtc = utc,
                IsActive = true
            },
            new CommissionRateRule
            {
                SlabKey = CommissionSlabKeys.BetweenFiftyLakhAndOneCrore,
                RatePercent = 1.75m,
                Version = 1,
                EffectiveFromUtc = utc,
                IsActive = true
            },
            new CommissionRateRule
            {
                SlabKey = CommissionSlabKeys.AboveOneCrore,
                RatePercent = 1.5m,
                Version = 1,
                EffectiveFromUtc = utc,
                IsActive = true
            });

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async Task EnsureDemoUsersAsync(UserManager<ApplicationUser> userManager, CancellationToken cancellationToken)
    {
        await EnsureUserAsync(
                userManager,
                email: "broker@demo.local",
                password: "Broker!234",
                displayName: "Demo Broker",
                phone: "+10000000001",
                ApplicationRoles.Broker,
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureUserAsync(
                userManager,
                email: "seeker@demo.local",
                password: "Seeker!234",
                displayName: "Demo Seeker",
                phone: "+10000000002",
                ApplicationRoles.HouseSeeker,
                cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string displayName,
        string? phone,
        string role,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var existing = await userManager.FindByEmailAsync(email).ConfigureAwait(false);
        if (existing is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName,
            PhoneNumber = phone,
            PhoneNumberConfirmed = phone is not null
        };

        var result = await userManager.CreateAsync(user, password).ConfigureAwait(false);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to create demo user {email}: {string.Join(',', result.Errors.Select(e => e.Description))}");
        }

        await userManager.AddToRoleAsync(user, role).ConfigureAwait(false);
    }
}
