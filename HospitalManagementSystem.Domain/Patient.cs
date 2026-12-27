namespace HospitalManagementSystem.Domain;

public sealed class Patient
{
    public Patient(int id, string fullName, string bloodType = "Unknown")
    {
        Id = id;
        FullName = fullName;
        BloodType = bloodType;
    }

    public int Id { get; }
    public string FullName { get; set; }
    public string BloodType { get; }
}
