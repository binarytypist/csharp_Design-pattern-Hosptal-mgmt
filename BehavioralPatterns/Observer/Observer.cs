using HospitalManagementSystem.Domain;

namespace HospitalManagementSystem.Observer;

public interface IAppointmentObserver
{
    void Update(Appointment appointment);
}

public sealed class AppointmentSubject
{
    private readonly List<IAppointmentObserver> _observers = new();

    public void Attach(IAppointmentObserver observer) => _observers.Add(observer);
    public void Detach(IAppointmentObserver observer) => _observers.Remove(observer);

    public void Notify(Appointment appointment)
    {
        foreach (IAppointmentObserver observer in _observers)
        {
            observer.Update(appointment);
        }
    }
}

public sealed class EmailNotificationObserver : IAppointmentObserver
{
    public void Update(Appointment appointment)
    {
        Notification notification = new(1, appointment.Patient.FullName, $"Appointment {appointment.Id} is {appointment.Status}.", NotificationChannel.Email)
        {
            IsSent = true
        };
        Console.WriteLine($"Email sent: {notification.Message}");
    }
}

public sealed class SmsNotificationObserver : IAppointmentObserver
{
    public void Update(Appointment appointment)
    {
        Notification notification = new(2, appointment.Patient.FullName, $"Appointment {appointment.Id} is {appointment.Status}.", NotificationChannel.Sms)
        {
            IsSent = true
        };
        Console.WriteLine($"SMS sent: {notification.Message}");
    }
}
