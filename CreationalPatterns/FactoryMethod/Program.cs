using HospitalManagementSystem.Domain;
using HospitalManagementSystem.FactoryMethod;

Patient patient = new(1, "Alice Smith", "A+");
AppointmentFactory dentistFactory = new DentistAppointmentFactory();
AppointmentFactory cardiologistFactory = new CardiologistAppointmentFactory();

Appointment dental = dentistFactory.CreateAppointment(patient, "Dr. Smith", 101);
Appointment cardiac = cardiologistFactory.CreateAppointment(patient, "Dr. Jones", 102);

Console.WriteLine($"{dental.Doctor.FullName}: {dental.Doctor.Specialization}");
Console.WriteLine($"{cardiac.Doctor.FullName}: {cardiac.Doctor.Specialization}");
