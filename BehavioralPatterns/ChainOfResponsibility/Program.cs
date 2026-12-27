using HospitalManagementSystem.ChainOfResponsibility;
using HospitalManagementSystem.Domain;

Patient patient = new(1, "Alice Smith");
PatientRequest request = new(patient, 500m);
ApprovalHandler reception = new ReceptionApprovalHandler();
ApprovalHandler doctor = new DoctorApprovalHandler();
ApprovalHandler finance = new FinanceApprovalHandler();
reception.SetNext(doctor).SetNext(finance);

reception.Handle(request);
Console.WriteLine($"Request approved: {request.IsApproved}");
