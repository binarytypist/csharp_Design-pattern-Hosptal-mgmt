using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Interpreter;

Patient alice = new(1, "Alice Smith");
Patient bob = new(2, "Bob Jones");
Doctor cardiologist = new(3, "Dr. Jones", DoctorSpecialization.Cardiology);
Doctor dentist = new(4, "Dr. Smith", DoctorSpecialization.Dentistry);
Appointment[] appointments =
[
    new(1, alice, cardiologist, DateTime.UtcNow.AddDays(1)),
    new(2, bob, dentist, DateTime.UtcNow.AddDays(2))
];

IHospitalSearchExpression expression = new AndExpression(
    new PatientNameExpression("Alice"),
    new DoctorSpecializationExpression(DoctorSpecialization.Cardiology));

foreach (Appointment appointment in appointments)
{
    if (expression.Interpret(appointment))
    {
        Console.WriteLine($"Match: {appointment.Patient.FullName} with {appointment.Doctor.FullName}");
    }
}
