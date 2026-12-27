namespace HospitalManagementSystem.Domain;

public sealed class Payment
{
    public Payment(int id, int invoiceId, decimal amount, string method)
    {
        Id = id;
        InvoiceId = invoiceId;
        Amount = amount;
        Method = method;
        Status = PaymentStatus.Pending;
    }

    public int Id { get; }
    public int InvoiceId { get; }
    public decimal Amount { get; }
    public string Method { get; }
    public PaymentStatus Status { get; set; }
}
