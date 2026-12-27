using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Strategy;

Invoice invoice = new(1, "Alice Smith", 200m);
BillingContext billing = new(new StandardBillingStrategy());
Console.WriteLine($"Standard: {billing.Calculate(invoice):C}");
billing.SetStrategy(new InsuranceBillingStrategy());
Console.WriteLine($"Insurance: {billing.Calculate(invoice):C}");
billing.SetStrategy(new EmergencyBillingStrategy());
Console.WriteLine($"Emergency: {billing.Calculate(invoice):C}");
