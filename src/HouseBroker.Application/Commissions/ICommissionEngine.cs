namespace HouseBroker.Application.Commissions;

public interface ICommissionEngine
{
    Task<CommissionResult> CalculateAsync(decimal price, CancellationToken cancellationToken = default);
}
