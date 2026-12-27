using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Prototype;

public sealed class MedicalReportTemplate
{
    public MedicalReportTemplate(int id, int patientId, string title, string content)
    {
        Id = id;
        PatientId = patientId;
        Title = title;
        Content = content;
    }

    public int Id { get; }
    public int PatientId { get; }
    public string Title { get; set; }
    public string Content { get; set; }

    public MedicalReportTemplate Clone() => new(Id, PatientId, Title, Content);

    public MedicalReport ToMedicalReport() => new(Id, PatientId, Title, Content);
}
