using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Mediator;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
Appointment appointment = new(1, patient, doctor, DateTime.UtcNow.AddDays(1));
HospitalMediator mediator = new();

mediator.RequestAppointment(appointment);
