using FluentValidation;

namespace HouseBroker.Application.Listings.Validators;

public sealed class ListingSearchQueryValidator : AbstractValidator<ListingSearchQuery>
{
    public ListingSearchQueryValidator()
    {
        RuleFor(x => x.MinPrice)
            .LessThanOrEqualTo(x => x.MaxPrice!.Value)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
            .WithMessage("minPrice must be less than or equal to maxPrice.");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("page must be greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("pageSize must be between 1 and 100.");
    }
}
