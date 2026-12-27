using HospitalManagementSystem.Command;
using HospitalManagementSystem.Domain;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
Appointment appointment = new(1, patient, doctor, DateTime.UtcNow.AddDays(1));
AppointmentCommandInvoker invoker = new();

invoker.SetCommand(new BookAppointmentCommand(appointment));
invoker.Execute();
invoker.Undo();
invoker.SetCommand(new CancelAppointmentCommand(appointment));
invoker.Execute();
invoker.Undo();

Console.WriteLine($"Final appointment status: {appointment.Status}");
