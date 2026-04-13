using FluentAssertions;
using HouseBroker.Application.Abstractions.Caching;
using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Application.Commissions;
using HouseBroker.Application.Listings;
using HouseBroker.Domain.Entities;
using HouseBroker.Domain.Enums;
using Moq;

namespace HouseBroker.Tests;

public sealed class ListingServiceTests
{
    [Fact]
    public async Task CreateAsync_persists_commission_fields_and_invalidates_search_cache()
    {
        var repo = new Mock<IPropertyListingRepository>();
        PropertyListing? captured = null;
        repo.Setup(x => x.AddAsync(It.IsAny<PropertyListing>(), It.IsAny<CancellationToken>()))
            .Callback<PropertyListing, CancellationToken>((l, _) => captured = l)
            .Returns(Task.CompletedTask);

        var commission = new Mock<ICommissionEngine>();
        commission.Setup(x => x.CalculateAsync(12_000_000m, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CommissionResult(1.5m, 180_000m, 2, DateTimeOffset.UtcNow));

        var cache = new Mock<IListingCache>();

        var sut = new ListingService(repo.Object, commission.Object, cache.Object);

        var request = new CreateListingRequest
        {
            Title = "Sea-facing apartment",
            Description = "Bright and airy",
            PropertyType = PropertyType.Apartment,
            Location = "Marine Drive",
            City = "Mumbai",
            Country = "IN",
            Price = 12_000_000m,
            Features = "Parking,Gym",
            ImageUrls = new[] { "https://example.com/a.jpg" }
        };

        var broker = new BrokerProfileSnapshot("Broker Name", "broker@example.com", "+100");

        var result = await sut.CreateAsync(request, "broker-1", broker);
        var dto = result.Value!;

        result.Succeeded.Should().BeTrue();
        dto.EstimatedCommissionAmount.Should().Be(180_000m);
        dto.EstimatedCommissionRatePercent.Should().Be(1.5m);
        dto.CommissionRuleVersion.Should().Be(2);

        captured.Should().NotBeNull();
        captured!.EstimatedCommissionAmount.Should().Be(180_000m);
        captured.BrokerDisplayName.Should().Be("Broker Name");

        cache.Verify(x => x.RemoveByPrefix("listing-search:"), Times.Once);
    }

    [Fact]
    public async Task GetPublicAsync_returns_cached_value_when_present()
    {
        var repo = new Mock<IPropertyListingRepository>();
        var cache = new Mock<IListingCache>();
        var cached = new PublicListingDto { Id = Guid.NewGuid(), Title = "Cached" };
        cache.Setup(x => x.GetAsync<PublicListingDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        var sut = new ListingService(repo.Object, Mock.Of<ICommissionEngine>(), cache.Object);

        var result = await sut.GetPublicAsync(cached.Id);

        result.Should().BeSameAs(cached);
        repo.Verify(x => x.GetByIdWithImagesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SearchAsync_returns_paginated_result_and_preserves_metadata()
    {
        var repo = new Mock<IPropertyListingRepository>();
        repo.Setup(x => x.SearchAsync(
                "Mumbai",
                null,
                1_000_000m,
                10_000_000m,
                PropertyType.Apartment,
                true,
                2,
                5,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<PropertyListing>
            {
                Items =
                [
                    new PropertyListing
                    {
                        Id = Guid.NewGuid(),
                        BrokerId = "b-1",
                        Title = "Listing A",
                        Description = "Desc",
                        PropertyType = PropertyType.Apartment,
                        Location = "Andheri",
                        City = "Mumbai",
                        Country = "IN",
                        Price = 2_000_000m,
                        Features = "Lift",
                        BrokerDisplayName = "Broker",
                        BrokerEmail = "broker@test.local",
                        IsPublished = true
                    }
                ],
                Page = 2,
                PageSize = 5,
                TotalCount = 11
            });

        var cache = new Mock<IListingCache>();
        var sut = new ListingService(repo.Object, Mock.Of<ICommissionEngine>(), cache.Object);

        var result = await sut.SearchAsync(new ListingSearchQuery
        {
            City = "Mumbai",
            MinPrice = 1_000_000m,
            MaxPrice = 10_000_000m,
            PropertyType = PropertyType.Apartment,
            Page = 2,
            PageSize = 5
        });

        result.Succeeded.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Page.Should().Be(2);
        result.Value.PageSize.Should().Be(5);
        result.Value.TotalCount.Should().Be(11);
        result.Value.TotalPages.Should().Be(3);
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0].Title.Should().Be("Listing A");
    }
}
