using HouseBroker.Application.Abstractions.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HouseBroker.Api.Filters;

public sealed class BrokerProfileActionFilter : IAsyncActionFilter
{
    public const string BrokerProfileItemKey = "CurrentBrokerProfile";

    private readonly IBrokerProfileProvider _brokerProfileProvider;

    public BrokerProfileActionFilter(IBrokerProfileProvider brokerProfileProvider)
    {
        _brokerProfileProvider = brokerProfileProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = context.HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var brokerProfile = await _brokerProfileProvider.GetAsync(userId, context.HttpContext.RequestAborted).ConfigureAwait(false);
        if (brokerProfile is null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        context.HttpContext.Items[BrokerProfileItemKey] = brokerProfile;
        await next().ConfigureAwait(false);
    }
}
