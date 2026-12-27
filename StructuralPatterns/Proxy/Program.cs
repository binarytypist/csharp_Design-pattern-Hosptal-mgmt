using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Proxy;

MedicalReport report = new(1, 1, "Blood test", "CBC results");
IMedicalReportService service = new MedicalReportProxy(new RealMedicalReportService(report));

Console.WriteLine(service.GetReport(1, "Doctor").Title);
try
{
    service.GetReport(1, "Guest");
}
catch (UnauthorizedAccessException exception)
{
    Console.WriteLine(exception.Message);
}
