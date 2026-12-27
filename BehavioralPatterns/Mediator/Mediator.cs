using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Mediator;

public interface IHospitalMediator
{
    void RequestAppointment(Appointment appointment);
}

public abstract class HospitalDepartment
{
    protected HospitalDepartment(IHospitalMediator mediator)
    {
        Mediator = mediator;
    }

    protected IHospitalMediator Mediator { get; }
    public abstract void Receive(string message);
}

public sealed class ReceptionDepartment : HospitalDepartment
{
    public ReceptionDepartment(IHospitalMediator mediator) : base(mediator) { }
    public override void Receive(string message) => Console.WriteLine($"Reception: {message}");
}

public sealed class DoctorDepartment : HospitalDepartment
{
    public DoctorDepartment(IHospitalMediator mediator) : base(mediator) { }
    public override void Receive(string message) => Console.WriteLine($"Doctor department: {message}");
}

public sealed class BillingDepartment : HospitalDepartment
{
    public BillingDepartment(IHospitalMediator mediator) : base(mediator) { }
    public override void Receive(string message) => Console.WriteLine($"Billing: {message}");
}

public sealed class HospitalMediator : IHospitalMediator
{
    private readonly ReceptionDepartment _reception;
    private readonly DoctorDepartment _doctors;
    private readonly BillingDepartment _billing;

    public HospitalMediator()
    {
        _reception = new ReceptionDepartment(this);
        _doctors = new DoctorDepartment(this);
        _billing = new BillingDepartment(this);
    }

    public void RequestAppointment(Appointment appointment)
    {
        _reception.Receive($"New appointment for {appointment.Patient.FullName}.");
        _doctors.Receive($"Please review appointment {appointment.Id}.");
        _billing.Receive($"Prepare invoice for appointment {appointment.Id}.");
    }
}
