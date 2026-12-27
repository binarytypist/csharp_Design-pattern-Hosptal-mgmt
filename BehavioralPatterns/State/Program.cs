using HospitalManagementSystem.Domain;
using HospitalManagementSystem.State;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
Appointment appointment = new(1, patient, doctor, DateTime.UtcNow.AddDays(1));
AppointmentStateManager stateManager = new();

stateManager.Process(appointment);
Console.WriteLine($"After first transition: {appointment.Status}");
stateManager.Process(appointment);
Console.WriteLine($"After second transition: {appointment.Status}");
