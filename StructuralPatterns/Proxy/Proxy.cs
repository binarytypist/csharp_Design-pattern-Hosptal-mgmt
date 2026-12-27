using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Proxy;

public interface IMedicalReportService
{
    MedicalReport GetReport(int reportId, string role);
}

public sealed class RealMedicalReportService : IMedicalReportService
{
    private readonly Dictionary<int, MedicalReport> _reports;

    public RealMedicalReportService(params MedicalReport[] reports)
    {
        _reports = reports.ToDictionary(report => report.Id);
    }

    public MedicalReport GetReport(int reportId, string role) =>
        _reports.TryGetValue(reportId, out MedicalReport? report)
            ? report
            : throw new KeyNotFoundException($"Report {reportId} was not found.");
}

public sealed class MedicalReportProxy : IMedicalReportService
{
    private readonly RealMedicalReportService _realService;

    public MedicalReportProxy(RealMedicalReportService realService)
    {
        _realService = realService;
    }

    public MedicalReport GetReport(int reportId, string role)
    {
        if (role != "Doctor" && role != "Admin")
        {
            throw new UnauthorizedAccessException("Access to the medical report is denied.");
        }

        return _realService.GetReport(reportId, role);
    }
}
