using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Flyweight;

MedicalProcedureFlyweightFactory factory = new();
MedicalProcedureDescription description = factory.Get("APPY", "Appendectomy", 60);
Patient patient = new(1, "Alice Smith");
HospitalRoom room = new("E-1", RoomType.Emergency);
MedicalProcedureContext first = new(patient, room, description);
MedicalProcedureContext second = new(new Patient(2, "Bob Jones"), new HospitalRoom("E-2", RoomType.Emergency), factory.Get("APPY", "Appendectomy", 60));

Console.WriteLine(first.Describe());
Console.WriteLine($"Shared description: {ReferenceEquals(first.Description, second.Description)}");
Console.WriteLine($"Cached procedures: {factory.CachedCount}");
