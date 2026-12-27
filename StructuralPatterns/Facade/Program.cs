using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Facade;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
HospitalRoom room = new("P-101", RoomType.Private);
HospitalAdmissionFacade facade = new();

Console.WriteLine(facade.AdmitPatient(patient, doctor, room));
