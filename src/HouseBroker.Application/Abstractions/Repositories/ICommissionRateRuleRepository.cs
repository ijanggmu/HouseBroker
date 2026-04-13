using HouseBroker.Application.Commissions;
using HouseBroker.Domain.Entities;

namespace HouseBroker.Application.Abstractions.Repositories;

public interface ICommissionRateRuleRepository
    : IRepository<CommissionRateRule, int>
{
    Task<IReadOnlyDictionary<string, CommissionRateSnapshot>> GetActiveRatesBySlabKeyAsync(DateTimeOffset atUtc, CancellationToken cancellationToken = default);
}
