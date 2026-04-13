using Microsoft.AspNetCore.Mvc;

namespace HouseBroker.Api.Filters;

public sealed class RequireBrokerProfileAttribute : TypeFilterAttribute
{
    public RequireBrokerProfileAttribute() : base(typeof(BrokerProfileActionFilter))
    {
    }
}
