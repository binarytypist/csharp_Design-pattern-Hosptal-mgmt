using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Visitor;

PatientEntity patient = new(new Patient(1, "Alice Smith"));
DoctorEntity doctor = new(new Doctor(2, "Dr. Jones", DoctorSpecialization.Cardiology));
InvoiceEntity invoice = new(new Invoice(1, "Alice Smith", 200m));
HospitalReportVisitor visitor = new();

patient.Accept(visitor);
doctor.Accept(visitor);
invoice.Accept(visitor);
