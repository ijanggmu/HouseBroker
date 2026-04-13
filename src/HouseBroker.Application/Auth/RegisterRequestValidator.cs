using FluentValidation;
using HouseBroker.Domain.Common;

namespace HouseBroker.Application.Auth;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Role)
            .Must(r => r is ApplicationRoles.HouseSeeker or ApplicationRoles.Broker)
            .WithMessage($"Role must be '{ApplicationRoles.HouseSeeker}' or '{ApplicationRoles.Broker}'.");
    }
}
