using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Iterator;

public interface IPatientIterator
{
    bool MoveNext();
    Patient Current { get; }
}

public interface IPatientCollection
{
    IPatientIterator CreateIterator();
}

public sealed class PatientIterator : IPatientIterator
{
    private readonly IReadOnlyList<Patient> _patients;
    private int _index = -1;

    public PatientIterator(IReadOnlyList<Patient> patients)
    {
        _patients = patients;
    }

    public Patient Current => _patients[_index];

    public bool MoveNext()
    {
        _index++;
        return _index < _patients.Count;
    }
}

public sealed class HospitalPatientCollection : IPatientCollection
{
    private readonly List<Patient> _patients = new();

    public void Add(Patient patient) => _patients.Add(patient);
    public IPatientIterator CreateIterator() => new PatientIterator(_patients);
}
