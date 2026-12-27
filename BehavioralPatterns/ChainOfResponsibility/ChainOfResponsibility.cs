using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.ChainOfResponsibility;

public sealed class PatientRequest
{
    public PatientRequest(Patient patient, decimal amount)
    {
        Patient = patient;
        Amount = amount;
    }

    public Patient Patient { get; }
    public decimal Amount { get; }
    public bool IsApproved { get; set; }
}

public abstract class ApprovalHandler
{
    private ApprovalHandler? _next;

    protected ApprovalHandler(string name)
    {
        Name = name;
    }

    protected string Name { get; }

    public ApprovalHandler SetNext(ApprovalHandler next)
    {
        _next = next;
        return next;
    }

    public void Handle(PatientRequest request)
    {
        if (!CanApprove(request))
        {
            request.IsApproved = false;
            Console.WriteLine($"{Name} rejected the request.");
            return;
        }

        Console.WriteLine($"{Name} approved the request.");
        if (_next is null)
        {
            request.IsApproved = true;
            return;
        }

        _next.Handle(request);
    }

    protected abstract bool CanApprove(PatientRequest request);
}

public sealed class ReceptionApprovalHandler : ApprovalHandler
{
    public ReceptionApprovalHandler() : base("Reception") { }
    protected override bool CanApprove(PatientRequest request) => request.Patient.FullName.Length > 0;
}

public sealed class DoctorApprovalHandler : ApprovalHandler
{
    public DoctorApprovalHandler() : base("Doctor") { }
    protected override bool CanApprove(PatientRequest request) => true;
}

public sealed class FinanceApprovalHandler : ApprovalHandler
{
    public FinanceApprovalHandler() : base("Finance") { }
    protected override bool CanApprove(PatientRequest request) => request.Amount <= 1000m;
}
