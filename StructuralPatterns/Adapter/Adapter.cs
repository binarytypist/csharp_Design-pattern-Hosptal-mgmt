using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Adapter;

public interface ILegacyLaboratorySystem
{
    string RunTest(string testName);
}

public sealed class LegacyLaboratorySystem : ILegacyLaboratorySystem
{
    public string RunTest(string testName) => $"Legacy laboratory completed {testName}.";
}

public interface IHospitalLaboratoryService
{
    string RunTest(MedicalReport report);
}

public sealed class LaboratorySystemAdapter : IHospitalLaboratoryService
{
    private readonly ILegacyLaboratorySystem _legacySystem;

    public LaboratorySystemAdapter(ILegacyLaboratorySystem legacySystem)
    {
        _legacySystem = legacySystem;
    }

    public string RunTest(MedicalReport report) =>
        _legacySystem.RunTest($"{report.Title} for patient {report.PatientId}");
}
