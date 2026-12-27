using HospitalManagementSystem.Domain;
using HospitalManagementSystem.AbstractFactory;

Patient patient = new(1, "Alice Smith");
HospitalServiceFactory[] factories =
[
    new PublicHospitalServiceFactory(),
    new PrivateHospitalServiceFactory()
];

foreach (HospitalServiceFactory factory in factories)
{
    Console.WriteLine(factory.CreateRegistrationService().Register(patient));
    Invoice invoice = factory.CreateBillingService().CreateInvoice(patient);
    Console.WriteLine($"Invoice {invoice.Id}: {invoice.Amount:C}");
}
