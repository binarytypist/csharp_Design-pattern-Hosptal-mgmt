using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Facade;

public sealed class HospitalAdmissionFacade
{
    private readonly AppointmentService _appointmentService = new();
    private readonly RoomService _roomService = new();
    private readonly NotificationService _notificationService = new();

    public string AdmitPatient(Patient patient, Doctor doctor, HospitalRoom room)
    {
        if (!room.IsAvailable)
        {
            return $"Room {room.RoomNumber} is not available.";
        }

        _roomService.Assign(room);
        Appointment appointment = _appointmentService.Create(patient, doctor);
        Notification notification = _notificationService.Create(patient, appointment);
        return $"Admitted {patient.FullName} to room {room.RoomNumber}; appointment {appointment.Id} created.";
    }
}

public sealed class AppointmentService
{
    public Appointment Create(Patient patient, Doctor doctor) =>
        new(1, patient, doctor, DateTime.UtcNow.AddDays(1));
}

public sealed class RoomService
{
    public void Assign(HospitalRoom room) => room.IsAvailable = false;
}

public sealed class NotificationService
{
    public Notification Create(Patient patient, Appointment appointment) =>
        new(1, patient.FullName, $"Appointment {appointment.Id} confirmed.", NotificationChannel.Email)
        {
            IsSent = true
        };
}
