using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Strategy;

public interface IBillingStrategy
{
    decimal Calculate(Invoice invoice);
}

public sealed class StandardBillingStrategy : IBillingStrategy
{
    public decimal Calculate(Invoice invoice) => invoice.Amount;
}

public sealed class InsuranceBillingStrategy : IBillingStrategy
{
    public decimal Calculate(Invoice invoice) => invoice.Amount * 0.8m;
}

public sealed class EmergencyBillingStrategy : IBillingStrategy
{
    public decimal Calculate(Invoice invoice) => invoice.Amount * 1.5m;
}

public sealed class BillingContext
{
    private IBillingStrategy _strategy;

    public BillingContext(IBillingStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IBillingStrategy strategy) => _strategy = strategy;
    public decimal Calculate(Invoice invoice) => _strategy.Calculate(invoice);
}
