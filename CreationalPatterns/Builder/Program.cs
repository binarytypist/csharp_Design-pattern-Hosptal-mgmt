using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Builder;

Patient patient = new(1, "Alice Smith");
Doctor doctor = new(2, "Dr. Jones", DoctorSpecialization.Cardiology);
HospitalRoom room = new("P-101", RoomType.Private);

PatientAdmissionForm form = new PatientAdmissionFormBuilder()
    .ForPatient(patient)
    .WithDoctor(doctor)
    .WithRoom(room)
    .WithInsurance(true)
    .Build();

Console.WriteLine(form.Summary());
