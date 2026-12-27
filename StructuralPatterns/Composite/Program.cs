using HospitalManagementSystem.Composite;
using HospitalManagementSystem.Domain;

DepartmentGroup hospital = new("General Hospital");
DepartmentGroup cardiology = new("Cardiology");
cardiology.Add(new Department("Dr. Jones", new Doctor(1, "Dr. Jones", DoctorSpecialization.Cardiology), 1000m));
cardiology.Add(new Department("Dr. Smith", new Doctor(2, "Dr. Smith", DoctorSpecialization.Cardiology), 900m));
hospital.Add(cardiology);
hospital.Add(new Department("Emergency", new Doctor(3, "Dr. Brown", DoctorSpecialization.GeneralMedicine), 1200m));

hospital.Display("");
Console.WriteLine($"Total monthly cost: {hospital.GetMonthlyCost():C}");
