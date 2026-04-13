using FluentValidation;
using HouseBroker.Domain.Enums;

namespace HouseBroker.Application.Listings.Validators;

public abstract class ListingWriteRequestValidator<T> : AbstractValidator<T> where T : CreateListingRequest
{
    protected ListingWriteRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(8000);
        RuleFor(x => x.Location).NotEmpty().MaximumLength(500);
        RuleFor(x => x.City).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Features).MaximumLength(4000);
        RuleFor(x => x.Price).GreaterThan(0m);
        RuleFor(x => x.Bedrooms).GreaterThanOrEqualTo(0).When(x => x.Bedrooms.HasValue);
        RuleFor(x => x.Bathrooms).GreaterThanOrEqualTo(0).When(x => x.Bathrooms.HasValue);
        RuleFor(x => x.AreaSquareFeet).GreaterThan(0m).When(x => x.AreaSquareFeet.HasValue);
        RuleFor(x => x.PropertyType).IsInEnum().Must(v => Enum.IsDefined(typeof(PropertyType), v));
        RuleForEach(x => x.ImageUrls).Must(u => Uri.TryCreate(u, UriKind.Absolute, out _))
            .When(x => x.ImageUrls.Count > 0)
            .WithMessage("Image URLs must be absolute URIs when provided.");
    }
}

public sealed class CreateListingRequestValidator : ListingWriteRequestValidator<CreateListingRequest>;

public sealed class UpdateListingRequestValidator : ListingWriteRequestValidator<UpdateListingRequest>;
