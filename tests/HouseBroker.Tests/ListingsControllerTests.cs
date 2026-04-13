using System.Security.Claims;
using FluentAssertions;
using HouseBroker.Api.Contracts;
using HouseBroker.Api.Filters;
using HouseBroker.Api.Controllers.V1;
using HouseBroker.Application.Listings;
using HouseBroker.Domain.Common;
using HouseBroker.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HouseBroker.Tests;

public sealed class ListingsControllerTests
{
    [Fact]
    public async Task Create_returns_created_when_validation_passes()
    {
        var listings = new Mock<IListingService>();
        listings.Setup(x => x.CreateAsync(It.IsAny<CreateListingRequest>(), "broker-1", It.IsAny<BrokerProfileSnapshot>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                HouseBroker.Application.Common.Results.ServiceResult<BrokerListingDto>.Success(
                new BrokerListingDto
                {
                    Id = Guid.NewGuid(),
                    Title = "t",
                    Description = "d",
                    PropertyType = PropertyType.House,
                    Location = "l",
                    City = "c",
                    Country = "x",
                    Price = 100,
                    Features = "",
                    EstimatedCommissionAmount = 2,
                    EstimatedCommissionRatePercent = 2,
                    Images = Array.Empty<PropertyImageDto>()
                }));

        var sut = new ListingsController(listings.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        sut.ControllerContext.HttpContext.User = new ClaimsPrincipal(
            new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, "broker-1"), new Claim(ClaimTypes.Role, ApplicationRoles.Broker) },
                "Test"));
        sut.HttpContext.Items[BrokerProfileActionFilter.BrokerProfileItemKey] = new BrokerProfileSnapshot("B", "b@b.com", null);

        var request = new CreateListingRequest
        {
            Title = "t",
            Description = "d",
            PropertyType = PropertyType.House,
            Location = "l",
            City = "c",
            Country = "x",
            Price = 100,
            Features = "",
            ImageUrls = Array.Empty<string>()
        };

        var result = await sut.Create(request, CancellationToken.None);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.Value.Should().BeOfType<ApiResponse<BrokerListingDto>>();
    }
}
