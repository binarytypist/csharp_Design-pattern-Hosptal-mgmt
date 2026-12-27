namespace HospitalManagementSystem.Domain;

public sealed class Invoice
{
    public Invoice(int id, string patientName, decimal amount)
    {
        Id = id;
        PatientName = patientName;
        Amount = amount;
        Status = InvoiceStatus.Draft;
    }

    public int Id { get; }
    public string PatientName { get; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
}
