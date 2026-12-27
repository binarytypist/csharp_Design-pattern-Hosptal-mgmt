using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.TemplateMethod;

public abstract class PatientAdmissionTemplate
{
    public Appointment Admit(Patient patient, Doctor doctor, HospitalRoom room)
    {
        ValidatePatient(patient);
        AssignRoom(room);
        Appointment appointment = CreateAppointment(patient, doctor);
        SendNotification(appointment);
        return appointment;
    }

    protected abstract void ValidatePatient(Patient patient);
    protected abstract void AssignRoom(HospitalRoom room);

    protected virtual Appointment CreateAppointment(Patient patient, Doctor doctor) =>
        new(1, patient, doctor, DateTime.UtcNow.AddDays(1));

    protected virtual void SendNotification(Appointment appointment) =>
        Console.WriteLine($"Notification sent for appointment {appointment.Id}.");
}

public sealed class OutpatientAdmission : PatientAdmissionTemplate
{
    protected override void ValidatePatient(Patient patient) =>
        Console.WriteLine($"Validating outpatient {patient.FullName}.");

    protected override void AssignRoom(HospitalRoom room)
    {
        room.IsAvailable = false;
        Console.WriteLine($"Assigned outpatient room {room.RoomNumber}.");
    }
}

public sealed class InpatientAdmission : PatientAdmissionTemplate
{
    protected override void ValidatePatient(Patient patient) =>
        Console.WriteLine($"Validating inpatient {patient.FullName} and medical history.");

    protected override void AssignRoom(HospitalRoom room)
    {
        room.IsAvailable = false;
        Console.WriteLine($"Assigned inpatient room {room.RoomNumber}.");
    }
}
