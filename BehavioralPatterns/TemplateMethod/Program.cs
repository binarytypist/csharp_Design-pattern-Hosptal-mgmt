using HospitalManagementSystem.Domain;
using HospitalManagementSystem.TemplateMethod;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
PatientAdmissionTemplate outpatient = new OutpatientAdmission();
PatientAdmissionTemplate inpatient = new InpatientAdmission();

Appointment outpatientAppointment = outpatient.Admit(patient, doctor, new HospitalRoom("O-1", RoomType.General));
Appointment inpatientAppointment = inpatient.Admit(patient, doctor, new HospitalRoom("I-1", RoomType.Private));
Console.WriteLine($"Outpatient appointment: {outpatientAppointment.Id}");
Console.WriteLine($"Inpatient appointment: {inpatientAppointment.Id}");
