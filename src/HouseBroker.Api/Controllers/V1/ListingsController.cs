using HouseBroker.Api.Contracts;
using HouseBroker.Api.Controllers;
using HouseBroker.Api.Filters;
using HouseBroker.Application.Listings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HouseBroker.Api.Controllers.V1;

/// <summary>
/// Property listing CRUD for brokers and public search/detail for showcase scenarios.
/// </summary>
public sealed class ListingsController(
    IListingService listings) : BaseApiController
{
    [AllowAnonymous]
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PublicListingDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] ListingSearchQuery query, CancellationToken cancellationToken)
    {
        var results = await listings.SearchAsync(query, cancellationToken).ConfigureAwait(false);
        return HandleServiceResult(results);
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var listing = await listings.GetForViewerAsync(id, CurrentUserId, IsBroker, cancellationToken).ConfigureAwait(false);
        return HandleServiceResult(listing);
    }

    [Authorize(Roles = Domain.Common.ApplicationRoles.Broker)]
    [RequireBrokerProfile]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BrokerListingDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateListingRequest request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserId!;
        var broker = CurrentBrokerProfile!;
        var created = await listings.CreateAsync(request, userId, broker, cancellationToken).ConfigureAwait(false);
        return HandleServiceResult(created, value => CreatedResponse(nameof(GetById), new { id = value.Id }, value));
    }

    [Authorize(Roles = Domain.Common.ApplicationRoles.Broker)]
    [RequireBrokerProfile]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<BrokerListingDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateListingRequest request, CancellationToken cancellationToken)
    {
        var userId = CurrentUserId!;
        var broker = CurrentBrokerProfile!;
        var updated = await listings.UpdateAsync(id, request, userId, broker, cancellationToken).ConfigureAwait(false);
        return HandleServiceResult(updated);
    }

    [Authorize(Roles = Domain.Common.ApplicationRoles.Broker)]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await listings.DeleteAsync(id, CurrentUserId!, cancellationToken).ConfigureAwait(false);
        return HandleServiceResult(deleted, _ => NoContent());
    }
}
