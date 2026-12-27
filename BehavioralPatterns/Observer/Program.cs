using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Observer;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
Appointment appointment = new(1, patient, doctor, DateTime.UtcNow.AddDays(1));
AppointmentSubject subject = new();
subject.Attach(new EmailNotificationObserver());
subject.Attach(new SmsNotificationObserver());

appointment.Status = AppointmentStatus.Confirmed;
subject.Notify(appointment);
