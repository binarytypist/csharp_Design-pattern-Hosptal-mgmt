namespace HospitalManagementSystem.Domain;

public sealed class Appointment
{
    public Appointment(int id, Patient patient, Doctor doctor, DateTime scheduledAt)
    {
        Id = id;
        Patient = patient;
        Doctor = doctor;
        ScheduledAt = scheduledAt;
        Status = AppointmentStatus.Scheduled;
    }

    public int Id { get; }
    public Patient Patient { get; }
    public Doctor Doctor { get; }
    public DateTime ScheduledAt { get; set; }
    public AppointmentStatus Status { get; set; }
}
