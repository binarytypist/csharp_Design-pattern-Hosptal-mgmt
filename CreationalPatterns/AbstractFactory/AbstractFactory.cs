using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.AbstractFactory;

public interface IHospitalRegistrationService
{
    string Register(Patient patient);
}

public interface IBillingService
{
    Invoice CreateInvoice(Patient patient);
}

public abstract class HospitalServiceFactory
{
    public abstract IHospitalRegistrationService CreateRegistrationService();
    public abstract IBillingService CreateBillingService();
}

public sealed class PublicHospitalServiceFactory : HospitalServiceFactory
{
    public override IHospitalRegistrationService CreateRegistrationService() => new PublicRegistrationService();
    public override IBillingService CreateBillingService() => new PublicBillingService();
}

public sealed class PrivateHospitalServiceFactory : HospitalServiceFactory
{
    public override IHospitalRegistrationService CreateRegistrationService() => new PrivateRegistrationService();
    public override IBillingService CreateBillingService() => new PrivateBillingService();
}

public sealed class PublicRegistrationService : IHospitalRegistrationService
{
    public string Register(Patient patient) => $"Public hospital registered {patient.FullName}.";
}

public sealed class PrivateRegistrationService : IHospitalRegistrationService
{
    public string Register(Patient patient) => $"Private hospital registered {patient.FullName} with priority service.";
}

public sealed class PublicBillingService : IBillingService
{
    public Invoice CreateInvoice(Patient patient) =>
        new(1, patient.FullName, 100m) { Status = InvoiceStatus.Issued };
}

public sealed class PrivateBillingService : IBillingService
{
    public Invoice CreateInvoice(Patient patient) =>
        new(2, patient.FullName, 250m) { Status = InvoiceStatus.Issued };
}
