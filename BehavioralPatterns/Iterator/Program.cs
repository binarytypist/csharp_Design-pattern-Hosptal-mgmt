using HospitalManagementSystem.Domain;
using HospitalManagementSystem.Iterator;

HospitalPatientCollection patients = new();
patients.Add(new Patient(1, "Alice Smith"));
patients.Add(new Patient(2, "Bob Jones"));
patients.Add(new Patient(3, "Carol White"));

IPatientIterator iterator = patients.CreateIterator();
while (iterator.MoveNext())
{
    Console.WriteLine($"Patient: {iterator.Current.FullName}");
}
