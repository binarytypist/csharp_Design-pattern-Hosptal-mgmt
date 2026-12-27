using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Builder;

public sealed class PatientAdmissionForm
{
    public PatientAdmissionForm(Patient patient, Doctor doctor, HospitalRoom room, bool hasInsurance)
    {
        Patient = patient;
        Doctor = doctor;
        Room = room;
        HasInsurance = hasInsurance;
    }

    public Patient Patient { get; }
    public Doctor Doctor { get; }
    public HospitalRoom Room { get; }
    public bool HasInsurance { get; }

    public string Summary() =>
        $"Admission: {Patient.FullName}, doctor: {Doctor.FullName}, room: {Room.RoomNumber}, insurance: {HasInsurance}.";
}

public sealed class PatientAdmissionFormBuilder
{
    private Patient? _patient;
    private Doctor? _doctor;
    private HospitalRoom? _room;
    private bool _hasInsurance;

    public PatientAdmissionFormBuilder ForPatient(Patient patient)
    {
        _patient = patient;
        return this;
    }

    public PatientAdmissionFormBuilder WithDoctor(Doctor doctor)
    {
        _doctor = doctor;
        return this;
    }

    public PatientAdmissionFormBuilder WithRoom(HospitalRoom room)
    {
        _room = room;
        return this;
    }

    public PatientAdmissionFormBuilder WithInsurance(bool hasInsurance)
    {
        _hasInsurance = hasInsurance;
        return this;
    }

    public PatientAdmissionForm Build() => new(
        _patient ?? throw new InvalidOperationException("Patient is required."),
        _doctor ?? throw new InvalidOperationException("Doctor is required."),
        _room ?? throw new InvalidOperationException("Room is required."),
        _hasInsurance);
}
