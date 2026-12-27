namespace HospitalManagementSystem.Domain;

public sealed class MedicalReport
{
    public MedicalReport(int id, int patientId, string title, string content)
    {
        Id = id;
        PatientId = patientId;
        Title = title;
        Content = content;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; }
    public int PatientId { get; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; }
}
