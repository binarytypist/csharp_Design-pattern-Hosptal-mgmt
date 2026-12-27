using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Prototype;

MedicalReportTemplate original = new(1, 1, "Blood test template", "Fasting is required.");
MedicalReportTemplate copy = original.Clone();
copy.Title = "Updated blood test template";
copy.Content = "Fasting is required. Bring your insurance card.";

MedicalReport report = copy.ToMedicalReport();
Console.WriteLine($"Original: {original.Title}");
Console.WriteLine($"Copy: {report.Title} — {report.Content}");
