using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Flyweight;

public sealed class MedicalProcedureDescription
{
    public MedicalProcedureDescription(string code, string description, int estimatedDurationMinutes)
    {
        Code = code;
        Description = description;
        EstimatedDurationMinutes = estimatedDurationMinutes;
    }

    public string Code { get; }
    public string Description { get; }
    public int EstimatedDurationMinutes { get; }
}

public sealed class MedicalProcedureFlyweightFactory
{
    private readonly Dictionary<string, MedicalProcedureDescription> _descriptions = new();

    public MedicalProcedureDescription Get(string code, string description, int estimatedDurationMinutes)
    {
        if (!_descriptions.TryGetValue(code, out MedicalProcedureDescription? existing))
        {
            existing = new MedicalProcedureDescription(code, description, estimatedDurationMinutes);
            _descriptions.Add(code, existing);
        }

        return existing;
    }

    public int CachedCount => _descriptions.Count;
}

public sealed class MedicalProcedureContext
{
    public MedicalProcedureContext(Patient patient, HospitalRoom room, MedicalProcedureDescription description)
    {
        Patient = patient;
        Room = room;
        Description = description;
    }

    public Patient Patient { get; }
    public HospitalRoom Room { get; }
    public MedicalProcedureDescription Description { get; }

    public string Describe() => $"{Patient.FullName} in {Room.RoomNumber}: {Description.Description} ({Description.EstimatedDurationMinutes} min).";
}
