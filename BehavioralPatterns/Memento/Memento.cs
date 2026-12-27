using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Memento;

public sealed class PatientFormMemento
{
    public PatientFormMemento(string patientName, DoctorSpecialization specialization, string roomNumber)
    {
        PatientName = patientName;
        Specialization = specialization;
        RoomNumber = roomNumber;
    }

    public string PatientName { get; }
    public DoctorSpecialization Specialization { get; }
    public string RoomNumber { get; }
}

public sealed class PatientForm
{
    public string PatientName { get; set; } = string.Empty;
    public DoctorSpecialization Specialization { get; set; }
    public string RoomNumber { get; set; } = string.Empty;

    public PatientFormMemento Save() => new(PatientName, Specialization, RoomNumber);

    public void Restore(PatientFormMemento memento)
    {
        PatientName = memento.PatientName;
        Specialization = memento.Specialization;
        RoomNumber = memento.RoomNumber;
    }
}

public sealed class PatientFormCaretaker
{
    private PatientFormMemento? _memento;

    public void Save(PatientForm form) => _memento = form.Save();

    public void Restore(PatientForm form)
    {
        if (_memento is not null)
        {
            form.Restore(_memento);
        }
    }
}
