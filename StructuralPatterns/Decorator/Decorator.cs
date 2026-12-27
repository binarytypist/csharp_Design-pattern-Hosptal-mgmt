using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Decorator;

public interface IBillingService
{
    decimal CalculateTotal(Invoice invoice);
}

public sealed class BasicBillingService : IBillingService
{
    public decimal CalculateTotal(Invoice invoice) => invoice.Amount;
}

public abstract class BillingDecorator : IBillingService
{
    private readonly IBillingService _inner;

    protected BillingDecorator(IBillingService inner)
    {
        _inner = inner;
    }

    public virtual decimal CalculateTotal(Invoice invoice) => _inner.CalculateTotal(invoice);
}

public sealed class RoomServiceDecorator : BillingDecorator
{
    private readonly HospitalRoom _room;

    public RoomServiceDecorator(IBillingService inner, HospitalRoom room) : base(inner)
    {
        _room = room;
    }

    public override decimal CalculateTotal(Invoice invoice) =>
        base.CalculateTotal(invoice) + (_room.Type == RoomType.Private ? 50m : 20m);
}

public sealed class ExtraServiceDecorator : BillingDecorator
{
    private readonly string _service;
    private readonly decimal _fee;

    public ExtraServiceDecorator(IBillingService inner, string service, decimal fee) : base(inner)
    {
        _service = service;
        _fee = fee;
    }

    public override decimal CalculateTotal(Invoice invoice)
    {
        Console.WriteLine($"Added {_service} service.");
        return base.CalculateTotal(invoice) + _fee;
    }
}
