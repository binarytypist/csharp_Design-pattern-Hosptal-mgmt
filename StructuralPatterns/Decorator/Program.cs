using HospitalManagementSystem.Decorator;
using HospitalManagementSystem.Domain;

Invoice invoice = new(1, "Alice Smith", 100m);
HospitalRoom room = new("P-101", RoomType.Private);
IBillingService billing = new BasicBillingService();
billing = new RoomServiceDecorator(billing, room);
billing = new ExtraServiceDecorator(billing, "Physiotherapy", 30m);

Console.WriteLine($"Final bill: {billing.CalculateTotal(invoice):C}");
