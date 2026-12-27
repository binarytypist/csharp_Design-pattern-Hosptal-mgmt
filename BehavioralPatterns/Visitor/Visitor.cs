using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Visitor;

public interface IHospitalEntityVisitor
{
    void Visit(PatientEntity entity);
    void Visit(DoctorEntity entity);
    void Visit(InvoiceEntity entity);
}

public interface IHospitalEntity
{
    void Accept(IHospitalEntityVisitor visitor);
}

public sealed class PatientEntity : IHospitalEntity
{
    public PatientEntity(Patient patient)
    {
        Patient = patient;
    }

    public Patient Patient { get; }
    public void Accept(IHospitalEntityVisitor visitor) => visitor.Visit(this);
}

public sealed class DoctorEntity : IHospitalEntity
{
    public DoctorEntity(Doctor doctor)
    {
        Doctor = doctor;
    }

    public Doctor Doctor { get; }
    public void Accept(IHospitalEntityVisitor visitor) => visitor.Visit(this);
}

public sealed class InvoiceEntity : IHospitalEntity
{
    public InvoiceEntity(Invoice invoice)
    {
        Invoice = invoice;
    }

    public Invoice Invoice { get; }
    public void Accept(IHospitalEntityVisitor visitor) => visitor.Visit(this);
}

public sealed class HospitalReportVisitor : IHospitalEntityVisitor
{
    public void Visit(PatientEntity entity) =>
        Console.WriteLine($"Patient report: {entity.Patient.FullName}, blood type {entity.Patient.BloodType}.");

    public void Visit(DoctorEntity entity) =>
        Console.WriteLine($"Doctor report: {entity.Doctor.FullName}, {entity.Doctor.Specialization}.");

    public void Visit(InvoiceEntity entity) =>
        Console.WriteLine($"Invoice report: {entity.Invoice.PatientName}, {entity.Invoice.Amount:C}.");
}
