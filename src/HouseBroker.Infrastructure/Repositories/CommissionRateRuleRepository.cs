using HouseBroker.Application.Abstractions.Repositories;
using HouseBroker.Application.Commissions;
using HouseBroker.Domain.Entities;
using HouseBroker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HouseBroker.Infrastructure.Repositories;

public sealed class CommissionRateRuleRepository : EfRepository<CommissionRateRule, int>, ICommissionRateRuleRepository
{
    public CommissionRateRuleRepository(AppDbContext db) : base(db)
    {
    }

    public async Task<IReadOnlyDictionary<string, CommissionRateSnapshot>> GetActiveRatesBySlabKeyAsync(DateTimeOffset atUtc, CancellationToken cancellationToken = default)
    {
        var rows = await Db.CommissionRateRules
            .AsNoTracking()
            .Where(x => x.IsActive && x.EffectiveFromUtc <= atUtc && (x.EffectiveToUtc == null || x.EffectiveToUtc > atUtc))
            .OrderByDescending(x => x.Version)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return rows
            .GroupBy(x => x.SlabKey)
            .ToDictionary(
                x => x.Key,
                x =>
                {
                    var top = x.First();
                    return new CommissionRateSnapshot(top.SlabKey, top.RatePercent, top.Version, top.EffectiveFromUtc, top.EffectiveToUtc);
                });
    }
}
