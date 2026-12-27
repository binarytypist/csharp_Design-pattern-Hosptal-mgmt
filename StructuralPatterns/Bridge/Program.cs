using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Bridge;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
Appointment appointment = new(1, patient, doctor, DateTime.UtcNow.AddDays(1));
Payment payment = new(1, 1, 100m, "Card");

new AppointmentNotification(new AppointmentMessage(appointment), new EmailChannel()).Send();
new PaymentNotification(new PaymentMessage(payment), new SmsChannel()).Send();
