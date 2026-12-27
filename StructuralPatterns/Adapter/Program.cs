using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Adapter;

MedicalReport report = new(1, 1, "Blood test", "CBC");
IHospitalLaboratoryService laboratory = new LaboratorySystemAdapter(new LegacyLaboratorySystem());
Console.WriteLine(laboratory.RunTest(report));
