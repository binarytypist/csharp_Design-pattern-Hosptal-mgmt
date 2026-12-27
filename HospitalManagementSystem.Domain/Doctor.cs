namespace HospitalManagementSystem.Domain;

public sealed class Doctor
{
    public Doctor(int id, string fullName, DoctorSpecialization specialization)
    {
        Id = id;
        FullName = fullName;
        Specialization = specialization;
    }

    public int Id { get; }
    public string FullName { get; }
    public DoctorSpecialization Specialization { get; }
}
