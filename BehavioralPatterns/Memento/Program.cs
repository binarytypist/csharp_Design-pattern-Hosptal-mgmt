using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Memento;

PatientForm form = new()
{
    PatientName = "Alice Smith",
    Specialization = DoctorSpecialization.Cardiology,
    RoomNumber = "P-101"
};
PatientFormCaretaker caretaker = new();
caretaker.Save(form);

form.PatientName = "Changed Name";
form.RoomNumber = "E-1";
caretaker.Restore(form);

Console.WriteLine($"Restored draft: {form.PatientName}, {form.Specialization}, {form.RoomNumber}");
